using AutoMapper;
using Poktco.Core.DTOs.Order;
using Poktco.Core.Enums;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services.Programe;

namespace Poktco.Api.Helpers
{
    public class OrderMappingProfile : Profile
    {

        public OrderMappingProfile() 
        {
            
            // Order creation (client to entity)
            CreateMap<CreateOrderDto, Order>()
                .ForMember(dest => dest.Items, opt => opt.Ignore())
                .ForMember(dest => dest.OrderDate, opt => opt.Ignore())
                .ForMember(dest => dest.TotalAmount, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.PhoneNumberId, opt => opt.MapFrom(src => src.PhoneNumberId))
                .ForMember(dest => dest.AddressId, opt => opt.MapFrom(src => src.AddressId));


            // OrderDto (summary view)
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.DeliveryMethod, opt => opt.MapFrom(src => src.DeliveryMethod != null ? src.DeliveryMethod.Name : ""))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.AddressStreetSnapshot}, {src.AddressCitySnapshot}, {src.AddressCountrySnapshot}"))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumberSnapshot))
                .ForMember(dest => dest.PriceBeforeDiscount, opt => opt.MapFrom(src => src.SubTotalAmount))
                .ForMember(dest => dest.PriceAfterDiscount, opt => opt.MapFrom(src => src.TotalAmount))
                .ForMember(dest => dest.DiscountValue, opt => opt.MapFrom(src => src.DiscountAmount))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.User.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.User.LastName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.Payment != null ? src.Payment.Method : PaymentMethod.CashOnDelivery))
                .ForMember(dest => dest.TaxAmount, opt => opt.MapFrom(src => src.TaxAmount))
                .ForMember(dest => dest.DeliveryPrice, opt => opt.MapFrom(src => src.DeliveryPrice))
                .ForMember(dest => dest.FinalPrice, opt => opt.MapFrom(src => src.FinalPrice));

            // OrderDetailsDto (full details)
            CreateMap<Order, OrderDetailsDto>()
                .ForMember(dest => dest.DeliveryMethod, opt => opt.MapFrom(src => src.DeliveryMethod != null ? src.DeliveryMethod.Name : ""))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.AddressStreetSnapshot}, {src.AddressCitySnapshot}, {src.AddressCountrySnapshot}"))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumberSnapshot))
                .ForMember(dest => dest.CouponCode, opt => opt.MapFrom(src => src.Coupon != null ? src.Coupon.Code : null))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.PriceBeforeDiscount, opt => opt.MapFrom(src => src.SubTotalAmount))
                .ForMember(dest => dest.PriceAfterDiscount, opt => opt.MapFrom(src => src.TotalAmount))
                .ForMember(dest => dest.DiscountValue, opt => opt.MapFrom(src => src.DiscountAmount))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.User.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.User.LastName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.Payment != null ? src.Payment.Method : PaymentMethod.CashOnDelivery))
                .ForMember(dest => dest.TaxAmount, opt => opt.MapFrom(src => src.TaxAmount))
                .ForMember(dest => dest.DeliveryPrice, opt => opt.MapFrom(src => src.DeliveryPrice))
                .ForMember(dest => dest.FinalPrice, opt => opt.MapFrom(src => src.FinalPrice));

            CreateMap<Order, UpdateOrderStatusDto>();
           
        }    
    }
}
