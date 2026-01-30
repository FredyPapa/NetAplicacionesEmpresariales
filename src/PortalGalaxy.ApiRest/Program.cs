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
using Scalar.AspNetCore;
using Scrutor;

var builder = WebApplication.CreateBuilder(args);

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

//Con EF Core
app.MapGet("/api/categorias",async (ICategoriaRepository repository) =>
{
    var response = new BaseResponse<ICollection<CategoriaDtoResponse>>();
    try
    {
        var categorias = await repository.ListAsync();
        response.Data = categorias.Select(p => new CategoriaDtoResponse
        {
            Id = p.Id,
            Nombre = p.Nombre
        }).ToList();
        
        response.Success = true;
        
        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        response.ErrorMessage = $"Error al obtener las categorias {ex.Message}";
        return Results.Conflict(response);
    }
});

//Con SQL
app.MapGet("/api/categoriassql",(PortalGalaxyDbContext context) =>{
    var connection = context.Database.GetDbConnection();
    var categorias = new List<Categoria>();
    connection.Open();
    using (var command = connection.CreateCommand())
    {
        command.CommandText = "SELECT * FROM Categoria";
        var reader = command.ExecuteReader();
        while (reader.Read())
        {
            categorias.Add(new Categoria
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1)
            });
        }
        reader.Close();
        connection.Close();
    }
    return Results.Ok(categorias);
});

//Hacemos el llamado al DataSeeding
await using (var scope = app.Services.CreateAsyncScope())
{
    await UserDataSeeder.SeedAsync(scope.ServiceProvider);
}

//Se ejecuta la Aplicación
app.Run();

