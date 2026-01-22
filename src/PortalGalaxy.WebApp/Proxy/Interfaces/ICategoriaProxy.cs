using PortalGalaxy.Dto.Response;

namespace PortalGalaxy.WebApp.Proxy.Interfaces;

public interface ICategoriaProxy
{
    Task<ICollection<CategoriaDtoResponse>> ListAsync();
}