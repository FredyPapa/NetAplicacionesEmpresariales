using AutoMapper;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;
using PortalGalaxy.Entities;

namespace PortalGalaxy.Services.Profiles;

public class CategoriaProfile : Profile
{
    public CategoriaProfile()
    {
        CreateMap<Categoria,CategoriaDtoResponse>();
        
        CreateMap<CategoriaDtoRequest,Categoria>()
            .ReverseMap();
    }
}