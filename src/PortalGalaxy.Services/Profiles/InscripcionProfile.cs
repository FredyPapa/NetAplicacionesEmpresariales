using AutoMapper;
using PortalGalaxy.Common;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;
using PortalGalaxy.Entities;
using PortalGalaxy.Entities.Infos;

namespace PortalGalaxy.Services.Profiles;

public class InscripcionProfile : Profile
{
    public InscripcionProfile()
    {
        CreateMap<Inscripcion, InscripcionDtoResponse>();
        CreateMap<InscripcionDtoRequest, Inscripcion>();

        CreateMap<InscripcionInfo, InscripcionDtoResponse>()
            .ForMember(d => d.Fecha, opt => opt.MapFrom(s=>s.Fecha.ToLocalTime().ToString(Constantes.FormatoFecha)));
    }
}