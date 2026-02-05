using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;
using PortalGalaxy.WebApp.Proxy.Interfaces;

namespace PortalGalaxy.WebApp.Proxy.Services;

public class CategoriaProxy : CrudRestHelperBase<CategoriaDtoRequest,CategoriaDtoResponse>, ICategoriaProxy
{
    public CategoriaProxy(HttpClient httpClient) 
        : base("api/categorias",httpClient)
    {
    }
}