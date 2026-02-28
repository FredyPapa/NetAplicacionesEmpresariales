using AutoMapper;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;
using PortalGalaxy.Entities;
using PortalGalaxy.Entities.Infos;

namespace PortalGalaxy.Services.Profiles;

public class TallerProfile : Profile
{
    public TallerProfile()
    {
        CreateMap<TallerInfo, TallerDtoResponse>()
            .ForMember(dest => dest.Fecha, 
                opt => opt.MapFrom(src => 
                    src.Fecha.ToString("dd/MM/yyyy")));

        CreateMap<TallerDtoRequest, Taller>()
            .ReverseMap();
        
        CreateMap<InscritosPorTallerInfo, InscritosPorTallerDtoResponse>()
            .ForMember(dest => dest.Situacion, 
                opt => 
                    opt.MapFrom(src => src.Situacion.ToString().Replace('_',' ')));
        
        CreateMap<TallerHomeInfo, TallerHomeDtoResponse>();
    }
}