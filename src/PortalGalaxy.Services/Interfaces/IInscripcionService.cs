using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;

namespace PortalGalaxy.Services.Interfaces;

public interface IInscripcionService
{
    Task<PaginationResponse<InscripcionDtoResponse>> ListAsync(BusquedaInscripcionRequest request);
    Task<PaginationResponse<InscripcionDtoResponse>> ListAsync(int alumnoId, BusquedaMisInscripcionesRequest request);

    Task<BaseResponse> AddAsync(string email, InscripcionDtoRequest request);
    Task<BaseResponse<InscripcionDtoRequest>> FindByIdAsync(int id);
    Task<BaseResponse> UpdateAsync(string email, int id, InscripcionDtoRequest request);
    Task<BaseResponse> DeleteAsync(int id);
    Task<BaseResponse> AddMasivaAsync(InscripcionMasivaDtoRequest request);
    Task<BaseResponse> CambiarSituacionAsync(int id);
}