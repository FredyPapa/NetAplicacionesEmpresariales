using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace PortalGalaxy.DataAccess;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<GalaxyIdentityUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        //Esto es el Fluent API de EF Core
        builder.Entity<GalaxyIdentityUser>(e => e.ToTable("Usuario")); //AspNetUser
        builder.Entity<IdentityRole>(e => e.ToTable("Rol")); //AspNetRoles
        builder.Entity<IdentityUserRole<string>>(e => e.ToTable("UsuarioRol")); //AspNetUserRoles
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.Properties<string>().HaveMaxLength(150);
    }
}