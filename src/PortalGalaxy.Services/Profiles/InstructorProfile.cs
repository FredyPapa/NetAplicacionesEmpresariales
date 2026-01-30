using AutoMapper;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;
using PortalGalaxy.Entities;
using PortalGalaxy.Entities.Infos;

namespace PortalGalaxy.Services.Profiles;

public class InstructorProfile : Profile
{
    public InstructorProfile()
    {
        CreateMap<InstructorInfo, InstructorDtoResponse>();

        CreateMap<InstructorDtoRequest, Instructor>()
            .ReverseMap();
    }
}