using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortalGalaxy.Entities;

namespace PortalGalaxy.DataAccess.Configurations;

public class AlumnoConfiguration : IEntityTypeConfiguration<Alumno>
{
    public void Configure(EntityTypeBuilder<Alumno> builder)
    {
        //Definimos el nombre de la tabla, que corresponde con el nombre de la clase
        builder.ToTable(nameof(Alumno));
        
        //Establecemos configuraciones propias de la tabla
        builder.Property(p => p.Correo)
            .IsUnicode(false);   //Para que sea varchar en lugar de nvarchar (es decir no aceptará tildes, etc.) 
        builder.Property(p=>p.NroDocumento)
            .HasMaxLength(20); //Ancho del campo
        
        //Filtro para que sólo muestre los registros con Estado true
        builder.HasQueryFilter(p => p.Estado);
        
    }
}