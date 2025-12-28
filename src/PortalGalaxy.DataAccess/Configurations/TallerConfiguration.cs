using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortalGalaxy.Entities;

namespace PortalGalaxy.DataAccess.Configurations;

public class TallerConfiguration : IEntityTypeConfiguration<Taller>
{
    public void Configure(EntityTypeBuilder<Taller> builder)
    {
        //Definimos el nombre de la tabla, que corresponde con el nombre de la clase
        builder.ToTable(nameof(Taller));
        
        //Establecemos configuraciones propias de la tabla
        builder.Property(p=>p.PortadaUrl)
            .IsUnicode(false)   //Para que sea varchar en lugar de nvarchar (es decir no aceptará tildes, etc.) 
            .HasMaxLength(500); //Ancho del campo
        builder.Property(p=>p.TemarioUrl)
            .IsUnicode(false)
            .HasMaxLength(500);
        builder.Property(p => p.Descripcion)
            .HasMaxLength(2500);
        
        //Filtro para que sólo muestre los registros con Estado true
        builder.HasQueryFilter(p => p.Estado);
    }
}