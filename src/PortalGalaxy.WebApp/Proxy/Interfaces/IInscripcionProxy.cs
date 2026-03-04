using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;

namespace PortalGalaxy.WebApp.Proxy.Interfaces;

public interface IInscripcionProxy : ICrudRestHelper<InscripcionDtoRequest,InscripcionDtoResponse>
{
    Task<PaginationResponse<InscripcionDtoResponse>> ListAsync(BusquedaInscripcionRequest request);
    
    Task<PaginationResponse<InscripcionDtoResponse>> ListAsync(BusquedaMisInscripcionesRequest request);

    Task InscripcionMasivaAsync(InscripcionMasivaDtoRequest request);

    Task CambiarSituacionAsync(int id);
}