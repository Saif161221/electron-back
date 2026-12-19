using AutoMapper;
using Poktco.Core.DTOs.Coupons;
using Poktco.Core.DTOs.Users;
using Poktco.Core.Models.Entites;
using Poktco.Core.Models.Identity;

namespace Poktco.Api.Helpers
{
    public class CouponMappingProfile : Profile
    {
        public CouponMappingProfile() 
        {
            // Coupon
            CreateMap<Coupon, CouponDto>();
            CreateMap<CreateCouponDto, Coupon>();
            CreateMap<UpdateCouponDto, Coupon>();
            CreateMap<Coupon, CouponWithUsersDto>()
                .ForMember(dest => dest.Users, opt => opt.MapFrom(src => src.UserCoupons));
            CreateMap<Coupon, CouponDetailsDto>()
                .ForMember(dest => dest.UsedByUsers, opt => opt.MapFrom(src => src.UserCoupons));
            CreateMap<UserCoupon, UserCouponDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.FirstName} {src.User.LastName}" : ""))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User != null ? src.User.Email : ""))
                .ForMember(dest => dest.UsedAt, opt => opt.MapFrom(src => src.UsedAt));
            CreateMap<UserCoupon, CouponUsageDto>()
                .ForMember(dest => dest.CouponId, opt => opt.MapFrom(src => src.CouponId))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Coupon != null ? src.Coupon.Code : ""))
                .ForMember(dest => dest.DiscountType, opt => opt.MapFrom(src => src.Coupon != null ? src.Coupon.DiscountType : default))
                .ForMember(dest => dest.DiscountValue, opt => opt.MapFrom(src => src.Coupon != null ? src.Coupon.DiscountValue : 0))
                .ForMember(dest => dest.UsedAt, opt => opt.MapFrom(src => src.UsedAt));
            CreateMap<AppUser, UserWithCouponsDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? ""))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName ?? ""))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? ""))
                .ForMember(dest => dest.CouponsUsed, opt => opt.MapFrom(src => src.UserCoupons));

        }
    }
}
