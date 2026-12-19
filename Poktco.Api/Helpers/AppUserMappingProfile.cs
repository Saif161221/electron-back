using AutoMapper;
using Poktco.Core.DTOs.Users;
using Poktco.Core.Models.Account;
using Poktco.Core.Models.Identity;

namespace Poktco.Api.Helpers
{
    public class AppUserMappingProfile : Profile
    {
        public AppUserMappingProfile() 
        {
            CreateMap<AppUser, UsersDto>()
               .ForMember(dest => dest.PhoneNumbers, opt => opt.MapFrom(src => src.PhoneNumbers))
               .ForMember(dest => dest.Addresses, opt => opt.MapFrom(src => src.Addresses));

        }
    }
}
