using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PortalGalaxy.Common.Configuration;
using PortalGalaxy.DataAccess;
using PortalGalaxy.Dto.Response;
using PortalGalaxy.Entities;
using PortalGalaxy.Repositories.Interfaces;
using PortalGalaxy.Services.Interfaces;
using PortalGalaxy.Services.Profiles;
using QuestPDF.Infrastructure;
using Scalar.AspNetCore;
using Scrutor;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

var logger = new LoggerConfiguration()
    .WriteTo.Console(LogEventLevel.Information)
    .WriteTo.File("logs/log-.log", rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: LogEventLevel.Warning)
    .WriteTo.MSSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sinkOptions: new Serilog.Sinks.MSSqlServer.MSSqlServerSinkOptions
        {
            TableName = "ApiLogs",
            AutoCreateSqlTable = true
        },
        restrictedToMinimumLevel: LogEventLevel.Error)
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog(logger, true);

//Agregamos los CORS
string corsConfiguration = "PortalGalaxyCORS";

//
builder.Services.AddControllers();

// Add services to the container.
builder.Services.AddOpenApi();

//Configuración de CORS (políticas)
builder.Services.AddCors(policy =>
{
    policy.AddPolicy(corsConfiguration, p =>
    {
        p.AllowAnyOrigin();
        p.AllowAnyHeader();
        p.AllowAnyMethod();
    });
});

//Agregarmos la referencia al DBContext
builder.Services.AddDbContext<PortalGalaxyDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    //Para visualizar los parámetros de las consulas en Desarrollo
    if(builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

//Agregarmos la referencia al DBContext del Identity
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),    // Usa la misma cadena de conexión por lo cual las tablas se crearán en la misma BD
        c => c.MigrationsHistoryTable("SecurityMigrations"));   //Aquí definimos el nombre de la tabla de migración para este contexto
});

//SCRUTOR: Sirve para registrar las dependencias de forma automática
builder.Services.Scan(s => s
    .FromAssemblies(typeof(IUserService).Assembly, typeof(IAlumnoRepository).Assembly)
    .AddClasses(publicOnly:false)
    .UsingRegistrationStrategy(RegistrationStrategy.Skip)
    .AsMatchingInterface()
    .WithScopedLifetime()
);

//AUTOMMAPER
builder.Services.AddAutoMapper(c =>
{
    c.AddMaps(typeof(TallerProfile).Assembly);
});

//Configuramos ASP.NET Identity Core
builder.Services.AddIdentity<GalaxyIdentityUser, IdentityRole>(polices =>
{
    polices.Password.RequireDigit = false;
    polices.Password.RequiredLength = 8;
    polices.Password.RequireLowercase = true;
    polices.Password.RequireNonAlphanumeric = false;
    polices.Password.RequireUppercase = true;
    
    //Esto hará que los usuarios no tengan correos repetidos
    polices.User.RequireUniqueEmail = true;
    
    //Políticas del bloqueo de cuenta
    polices.Lockout.AllowedForNewUsers = true;
    polices.Lockout.MaxFailedAccessAttempts = 3;
    polices.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

//Configuramos el contexto de seguridad del API
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
{
    var secretKey = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"] 
                                           ?? throw new InvalidOperationException("No se ha configurado la llave secreta JWT."));

    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(secretKey)
    };
});

//Mapea el contenido de la configuración en una clase fuertemente tipada
builder.Services.Configure<AppSettings>(builder.Configuration);

QuestPDF.Settings.License = LicenseType.Community;
QuestPDF.Settings.EnableDebugging = true;

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();    //Expone los EndPoint's mejor que Swagger
}

app.UseHttpsRedirection();  //Redirecciona HTTP a HTTPS en caso exista

app.UseStaticFiles();
app.UseBlazorFrameworkFiles();

app.UseRouting();

//Agregamos el Middelware correspondiente al CORS
app.UseCors(corsConfiguration);

app.UseAuthentication();
app.UseAuthorization();

//Se indica al ApiRest que al correr la aplicación debe ubicar el index.html (que se encuentra en el wwwroot del WebApp)
app.MapFallbackToFile("index.html");

app.MapControllers();



//Hacemos el llamado al DataSeeding
await using (var scope = app.Services.CreateAsyncScope())
{
    await UserDataSeeder.SeedAsync(scope.ServiceProvider);
}

//Se ejecuta la Aplicación
app.Run();

