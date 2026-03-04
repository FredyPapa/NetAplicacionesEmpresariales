using Microsoft.EntityFrameworkCore;
using PortalGalaxy.DataAccess;
using PortalGalaxy.Entities;
using PortalGalaxy.Entities.Infos;
using PortalGalaxy.Repositories.Interfaces;

namespace PortalGalaxy.Repositories.Implementaciones;

public class InscripcionRepository : RepositoryBase<Inscripcion>, IInscripcionRepository
{
    public InscripcionRepository(PortalGalaxyDbContext context) : base(context)
    {
    }

    public async Task<(ICollection<InscripcionInfo> Colecction, int Total)> ListAsync(string? inscrito, string? taller, int? situacion, DateTime? fechaInicio, DateTime? fechaFin, int pagina,
        int filas)
    {
        var tupla = await ListAsync(predicate: p => p.Alumno.NombreCompleto.Contains(inscrito ?? string.Empty)
                                                    && p.Taller.Nombre.Contains(taller ?? string.Empty)  && (situacion == null ||
                                                        p.Situacion == (SituacionInscripcion)situacion)
                                                  
                                                    && (fechaInicio == null || fechaInicio <= p.FechaCreacion && fechaFin >= p.FechaCreacion),
            selector: p => new InscripcionInfo
            {
                Id = p.Id,
                Nombre = p.Alumno.NombreCompleto,
                Taller = p.Taller.Nombre,
                Fecha = p.FechaCreacion,
                Situacion = p.Situacion.ToString().Replace('_',' ')
            }, 
            orderBy: x => x.Id,
            relations: "Alumno,Taller",
            pageNumber: pagina,
            pageSize: filas);

        return tupla;
    }

    public async Task<(ICollection<InscripcionInfo> Colecction, int Total)> ListAsync(int idAlumno, string? taller, int? situacion, DateTime? fechaInicio, DateTime? fechaFin, int pagina,
        int filas)
    {
        var tupla = await ListAsync(predicate: p => p.AlumnoId == idAlumno
                                                    && p.Taller.Nombre.Contains(taller ?? string.Empty)  && (situacion == null ||
                                                        p.Situacion == (SituacionInscripcion)situacion)
                                                  
                                                    && (fechaInicio == null || fechaInicio <= p.FechaCreacion && fechaFin >= p.FechaCreacion),
            selector: p => new InscripcionInfo
            {
                Id = p.Id,
                Nombre = p.Alumno.NombreCompleto,
                Taller = p.Taller.Nombre,
                Fecha = p.FechaCreacion,
                Situacion = p.Situacion.ToString().Replace('_',' ')
            }, 
            orderBy: x => x.Id,
            relations: "Alumno,Taller",
            pageNumber: pagina,
            pageSize: filas);

        return tupla;
    }

    public async Task AddMasivaAsync(ICollection<Inscripcion> inscripciones)
    {
        await Context.Set<Inscripcion>().AddRangeAsync(inscripciones);
        await Context.SaveChangesAsync();
    }

    public async Task CambiarSituacion(int id)
    {
        var registro = await Context.Set<Inscripcion>().FindAsync(id);
        if (registro is null) throw new ArgumentException("No se encontró el registro");

        registro.Situacion = registro.Situacion == SituacionInscripcion.Asistira
            ? SituacionInscripcion.Cancelado
            : SituacionInscripcion.Asistira;

        await UpdateAsync();
    }
}