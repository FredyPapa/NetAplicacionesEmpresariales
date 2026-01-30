using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;

namespace PortalGalaxy.WebApp.Proxy.Interfaces;

public interface IInstructorProxy : ICrudRestHelper<InstructorDtoRequest,InstructorDtoResponse>
{
    Task<ICollection<InstructorDtoResponse>> ListAsync(string? filtro, string? nroDocumento, int? categoriaId);
}