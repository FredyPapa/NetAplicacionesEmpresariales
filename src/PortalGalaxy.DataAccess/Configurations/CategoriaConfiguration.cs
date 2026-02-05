using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortalGalaxy.Common;
using PortalGalaxy.Entities;

namespace PortalGalaxy.DataAccess.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        //Establecemos el nombre de la tabla, el cual corresponderá con el nombre de la clase
        builder.ToTable(nameof(Categoria));

        builder.Property(p => p.Descripcion)
            .HasMaxLength(500);
        
        //Data Seeding
        builder.HasData(new List<Categoria>
        {
            new() {Id = 1, Nombre = "NET", FechaCreacion = Constantes.FechaCreacionDefault},
            new() {Id = 2, Nombre = "Java", FechaCreacion = Constantes.FechaCreacionDefault},
            new() {Id = 3, Nombre = "Python", FechaCreacion = Constantes.FechaCreacionDefault},
            new() {Id = 4, Nombre = "JavaScript", FechaCreacion = Constantes.FechaCreacionDefault},
            new() {Id = 5, Nombre = "AWS", FechaCreacion = Constantes.FechaCreacionDefault}
        });
        
        //Filtro para que sólo muestre los registros con Estado true
        builder.HasQueryFilter(p => p.Estado);
    }
}