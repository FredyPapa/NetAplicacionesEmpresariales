using Microsoft.EntityFrameworkCore;
using PortalGalaxy.DataAccess;
using PortalGalaxy.Entities;
using PortalGalaxy.Entities.Infos;
using PortalGalaxy.Repositories.Interfaces;

namespace PortalGalaxy.Repositories.Implementaciones;

public class TallerRepository: RepositoryBase<Taller>, ITallerRepository
{
    public TallerRepository(PortalGalaxyDbContext context) : base(context)
    {
    }

    public async Task<(ICollection<TallerInfo> Collection, int Total)> ListarTalleresAsync(string? nombre, int? categoriaId, int? situacion, int pagina, int filas)
    {
        var tupla = await ListAsync(
            predicate: p => p.Nombre.Contains(nombre ?? string.Empty)
                                    && (categoriaId == null || p.CategoriaId == categoriaId)
                                    && (situacion == null || p.Situacion == (SituacionTaller)situacion)
                                    && p.Estado,
            selector: p => new TallerInfo
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Categoria = p.Categoria.Nombre,
                Instructor = p.Instructor.Nombres,
                Fecha = p.FechaInicio,
                Situacion = p.Situacion.ToString().Replace("_", " ")
            },
            orderBy: x => x.Id,
            relations: "Categoria,Instructor",
            pageNumber: pagina,
            pageSize: filas
        );
        return tupla;
    }

    public async Task<(ICollection<InscritosPorTallerInfo> Colecction, int Total)> ListAsync(int? instructorId, string? taller, int? situacion, DateOnly? fechaInicio, DateOnly? fechaFin, int pagina,
        int filas)
    {
        var tupla = await ListAsync(predicate: p => (instructorId == null || p.InstructorId == instructorId)
                                                    && p.Nombre.Contains(taller ?? string.Empty)
                                                    && (situacion == null || p.Situacion == (SituacionTaller)situacion)
                                                    && (fechaInicio == null || fechaInicio <= p.FechaInicio)
                                                    && (fechaFin == null || fechaFin >= p.FechaInicio),
            selector: p => new InscritosPorTallerInfo
            {
                Id = p.Id,
                Taller = p.Nombre,
                Categoria = p.Categoria.Nombre,
                Instructor = p.Instructor.Nombres,
                Fecha = p.FechaInicio.ToString("dd/MM/yyyy"),
                Situacion = p.Situacion.ToString(),
                Cantidad = p.Inscritos.Count
            },
            orderBy: x => x.Id,
            relations: "Instructor,Categoria",
            pageNumber: pagina,
            pageSize: filas);
        
        return tupla;
    }

    public async Task<(ICollection<TallerHomeInfo> Collection, int Total)> ListarTalleresHomeAsync(string? nombre, int? instructorId, DateOnly? fechaInicio, DateOnly? fechaFin, int pagina, int filas)
    {
        var tupla = await ListAsync(predicate: p => p.Nombre.Contains(nombre ?? string.Empty) 
                                                    && (instructorId == null || p.InstructorId == instructorId)
                                                    && (fechaInicio == null || fechaInicio <= p.FechaInicio)
                                                    && (fechaFin == null || fechaFin >= p.FechaInicio)
                                                    && p.Estado,
            selector: p => new TallerHomeInfo
            {
                Id = p.Id,
                Nombre = p.Nombre,
                FechaInicio = p.FechaInicio,
                HoraInicio = p.HoraInicio,
                PortadaUrl = p.PortadaUrl,
                TemarioUrl = p.TemarioUrl,
                Descripcion = p.Descripcion,
                Instructor = p.Instructor.Nombres
            }, 
            orderBy: x => x.Id,
            relations: "Instructor",
            pageNumber: pagina,
            pageSize: filas);
        
        return tupla;
    }

    public async Task<TallerHomeInfo?> ObtenerTallerHomeAsync(int id)
    {
        return await Context.Set<Taller>()
            .Where(p => p.Id == id)
            .Select(p => new TallerHomeInfo
            {
                Id = p.Id,
                Nombre = p.Nombre,
                FechaInicio = p.FechaInicio,
                HoraInicio = p.HoraInicio,
                PortadaUrl = p.PortadaUrl,
                TemarioUrl = p.TemarioUrl,
                Descripcion = p.Descripcion,
                Instructor = p.Instructor.Nombres
            })
            .FirstOrDefaultAsync();
    }
}