using AutoMapper;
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

        CreateMap<InscripcionInfo, InscripcionDtoResponse>();
    }
}