using HIS.Identity.Contracts.SystemUsers;
using HIS.Identity.Domain;
using AutoMapper;

namespace HIS.Identity.Application.Mappings;

public class SystemUserProfile : Profile
{
    public SystemUserProfile()
    {
        CreateMap<SystemUser, SystemUserDto>()
            .ReverseMap();

        CreateMap<CreateSystemUserDto, SystemUser>();

        CreateMap<UpdateSystemUserDto, SystemUser>()
            ;
    }
}