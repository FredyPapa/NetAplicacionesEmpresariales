using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;

namespace PortalGalaxy.Services.Interfaces;

public interface ITallerService
{
    Task<PaginationResponse<TallerDtoResponse>> ListAsync(BusquedaTallerRequest request);
    Task<PaginationResponse<TallerHomeDtoResponse>> ListarTalleresHomeAsync(BusquedaTallerHomeRequest request);
    Task<BaseResponse<TallerHomeDtoResponse>> GetTallerHomeAsync(int id);
    Task<BaseResponse> AddAsync(TallerDtoRequest request);
    Task<BaseResponse<TallerDtoRequest>> FindByIdAsync(int id);
    Task<BaseResponse> UpdateAsync(int id, TallerDtoRequest request);
    Task<BaseResponse> DeleteAsync(int id);
}