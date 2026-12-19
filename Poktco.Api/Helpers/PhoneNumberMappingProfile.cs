using AutoMapper;
using Poktco.Core.DTOs.PhoneNumber;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class PhoneNumberMappingProfile : Profile
    {
        public PhoneNumberMappingProfile() 
        {
            // PhoneNumber
            CreateMap<PhoneNumber, PhoneNumberDto>().ReverseMap();
            CreateMap<PhoneNumber, CreatePhoneNumberDto>().ReverseMap();
            CreateMap<PhoneNumber, UpdatePhoneNumberDto>().ReverseMap();
            CreateMap<PhoneNumber, PhoneAdminDto>().ReverseMap();

        }

    }
}
