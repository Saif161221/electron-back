using AutoMapper;
using Poktco.Core.DTOs.Address;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class AddressMappingProfile : Profile
    {
        public AddressMappingProfile() 
        {
            // Address
            CreateMap<Address, AddressDto>().ReverseMap();
            CreateMap<Address, CreateAddressDto>().ReverseMap();
            CreateMap<Address, UpdateAddressDto>().ReverseMap();
            CreateMap<Address, AddressAdminDto>().ReverseMap();
        }
    }
}
