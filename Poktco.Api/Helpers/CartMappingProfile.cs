using AutoMapper;
using Poktco.Core.DTOs.Cart;
using Poktco.Core.Enums;
using Poktco.Core.Helpers;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class CartMappingProfile : Profile
    {
        public CartMappingProfile()
        {
            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductNameSnapshot))
                .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src => src.ProductImageSnapshot))
                .ForMember(dest => dest.OriginalPrice, opt => opt.MapFrom(src => src.Product.Price))
                .ForMember(dest => dest.DiscountType, opt => opt.MapFrom(src =>
                    src.Product.Discount != null &&
                    src.Product.Discount.IsActive &&
                    src.Product.Discount.StartDate <= DateTime.UtcNow &&
                    src.Product.Discount.EndDate >= DateTime.UtcNow
                        ? (DiscountType?)src.Product.Discount.DiscountType
                        : (DiscountType?)null
                ))
                .ForMember(dest => dest.DiscountValue, opt => opt.MapFrom(src =>
                    src.Product.Discount != null &&
                    src.Product.Discount.IsActive &&
                    src.Product.Discount.StartDate <= DateTime.UtcNow &&
                    src.Product.Discount.EndDate >= DateTime.UtcNow
                        ? (decimal?)src.Product.Discount.Value
                        : (decimal?)null
                ));
                                             
            CreateMap<Cart, CartDto>();
            CreateMap<AddToCartDto, CartItem>();
            CreateMap<UpdateCartItemDto, CartItem>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId));

        }
    }
}
