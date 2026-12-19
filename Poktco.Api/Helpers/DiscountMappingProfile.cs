using AutoMapper;
using Poktco.Core.DTOs.Product;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class DiscountMappingProfile : Profile
    {
        public DiscountMappingProfile() 
        {
            // Discount
            CreateMap<ProductDiscountDto, Discount>().ReverseMap();
        }
    }
}
