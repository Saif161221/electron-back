using AutoMapper;
using Poktco.Core.DTOs.Favorite;
using Poktco.Core.DTOs.Product;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class FavoriteMappingProfile : Profile
    {
        public FavoriteMappingProfile() 
        {
            // Favorite   
            CreateMap<Favorite, FavoriteDto>()
               .ForMember(dest => dest.Product, opt => opt.MapFrom(src => src.Product));


            CreateMap<Favorite, CreateFavoriteDto>().ReverseMap();
            CreateMap<Favorite, FavoriteAdminDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product!.Name))
                .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src =>
                    src.Product!.Images.Any() ? src.Product.Images.First().ImageLink : null))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User!.FirstName + " " + src.User.LastName))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User!.Email));

        }
    }
}
