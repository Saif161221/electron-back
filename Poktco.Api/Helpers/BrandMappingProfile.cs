using AutoMapper;
using Poktco.Core.DTOs.Brands;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class BrandMappingProfile : Profile
    {
        public BrandMappingProfile() 
        {
            // Brand
            CreateMap<Brand, BrandDto>()
              .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image.ImageLink))
              .ReverseMap();

            CreateMap<CreateBrandDto, Brand>()
                .ForMember(dest => dest.Image, opt => opt.Ignore())
                .ForMember(dest => dest.ImageId, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<UpdateBrandDto, Brand>()
                .ForMember(dest => dest.Image, opt => opt.Ignore())
                .ForMember(dest => dest.ImageId, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<Brand, BrandWithProductsDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image.ImageLink))
                .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products))
                .ReverseMap();
        }

    }
}
