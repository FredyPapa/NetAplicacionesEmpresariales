using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;

namespace PortalGalaxy.WebApp.Proxy.Interfaces;

public interface IAlumnoProxy : ICrudRestHelper<AlumnoDtoRequest, AlumnoDtoResponse>
{
    Task<ICollection<AlumnoSimpleDtoResponse>> ListarAsync(string? filtro, string? nroDocumento);
}