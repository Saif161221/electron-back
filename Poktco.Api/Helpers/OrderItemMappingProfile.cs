using AutoMapper;
using Poktco.Core.DTOs.Order;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class OrderItemMappingProfile : Profile
    {
        public OrderItemMappingProfile() 
        {

            // OrderItem 
            CreateMap<CreateOrderItemDto, OrderItem>();
            CreateMap<OrderItem, OrderItemSnapshotDto>()
               .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
               .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductNameSnapshot))
               .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src => src.ProductImageSnapshot));

        }
    }
}
