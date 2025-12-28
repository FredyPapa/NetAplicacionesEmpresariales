using Microsoft.EntityFrameworkCore;
using PortalGalaxy.DataAccess;
using PortalGalaxy.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

//Agregarmos la referencia al DBContext
builder.Services.AddDbContext<PortalGalaxyDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

//Con EF Core
app.MapGet("/api/categorias",(PortalGalaxyDbContext context) =>{
    var categorias = context.Set<Categoria>()
        .ToList();
    return Results.Ok(categorias);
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

//Se ejecuta la Aplicación

app.Run();

