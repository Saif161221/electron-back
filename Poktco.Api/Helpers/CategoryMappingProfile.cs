using AutoMapper;
using Poktco.Core.DTOs.Categories;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class CategoryMappingProfile : Profile
    {
        public CategoryMappingProfile() 
        {
            // Category
            CreateMap<Category, CategoryDto>()
              .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image.ImageLink)).ReverseMap();
            CreateMap<CreateCategoryDto, Category>()
                .ForMember(dest => dest.Image, opt => opt.Ignore())
                .ForMember(dest => dest.ImageId, opt => opt.Ignore()).ReverseMap();
            CreateMap<UpdateCategoryDto, Category>()
                .ForMember(dest => dest.Image, opt => opt.Ignore())
                .ForMember(dest => dest.ImageId, opt => opt.Ignore()).ReverseMap();
            CreateMap<Category, CategoryWithProductsDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image.ImageLink))
                .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products)).ReverseMap();

        }
    }
}
