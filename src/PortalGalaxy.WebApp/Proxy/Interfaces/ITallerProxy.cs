using PortalGalaxy.Dto.Response;

namespace PortalGalaxy.WebApp.Proxy.Interfaces;

public interface ITallerProxy
{
    Task<PaginationResponse<TallerDtoResponse>> ListAsync(string? nombre, int? categoriaId, int? situacion, int pageNumber, int pageSize);
}