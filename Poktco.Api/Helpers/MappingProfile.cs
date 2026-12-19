using AutoMapper;
using Poktco.Core.DTOs.Address;
using Poktco.Core.DTOs.Brands;
using Poktco.Core.DTOs.Categories;
using Poktco.Core.DTOs.Coupons;
using Poktco.Core.DTOs.DeliveryMethod;
using Poktco.Core.DTOs.Favorite;
using Poktco.Core.DTOs.Order;
using Poktco.Core.DTOs.PhoneNumber;
using Poktco.Core.DTOs.Product;
using Poktco.Core.DTOs.Review;
using Poktco.Core.DTOs.Slider;
using Poktco.Core.DTOs.SliderImag;
using Poktco.Core.DTOs.Users;
using Poktco.Core.Enums;
using Poktco.Core.Models.Entites;
using Poktco.Core.Models.Identity;
using System.Security.Claims;

namespace Poktco.Api.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //// PhoneNumber
            //CreateMap<PhoneNumber, PhoneNumberDto>().ReverseMap();
            //CreateMap<PhoneNumber, CreatePhoneNumberDto>().ReverseMap();
            //CreateMap<PhoneNumber, UpdatePhoneNumberDto>().ReverseMap();
            //CreateMap<PhoneNumber, PhoneAdminDto>().ReverseMap();

            //// Address
            //CreateMap<Address, AddressDto>().ReverseMap();
            //CreateMap<Address, CreateAddressDto>().ReverseMap();
            //CreateMap<Address, UpdateAddressDto>().ReverseMap();
            //CreateMap<Address, AddressAdminDto>().ReverseMap();


            //// Category
            //CreateMap<Category, CategoryDto>()
            //  .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image.ImageLink)).ReverseMap();
            //CreateMap<CreateCategoryDto, Category>()
            //    .ForMember(dest => dest.Image, opt => opt.Ignore()) 
            //    .ForMember(dest => dest.ImageId, opt => opt.Ignore()).ReverseMap();
            //CreateMap<UpdateCategoryDto, Category>()
            //    .ForMember(dest => dest.Image, opt => opt.Ignore())
            //    .ForMember(dest => dest.ImageId, opt => opt.Ignore()).ReverseMap();
            //CreateMap<Category, CategoryWithProductsDto>()
            //    .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image.ImageLink))
            //    .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products)).ReverseMap();


            //// Brand
            //CreateMap<CreateBrandDto, Brand>().ReverseMap();
            //CreateMap<UpdateBrandDto, Brand>().ReverseMap();
            //CreateMap<Brand, BrandDto>().ReverseMap();
            //CreateMap<Brand, BrandWithProductsDto>()
            //    .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products)).ReverseMap();


            //// Slider
            //CreateMap<Slider, SliderDto>();
            //CreateMap<CreateSliderDto, Slider>();
            //CreateMap<UpdateSliderDto, Slider>();
            //CreateMap<Slider, SliderWithImagesDto>();


            //// SliderImage
            //CreateMap<Image, SliderImageDto>();
            //CreateMap<CreateSliderImageDto, Image>()
            //    .ForMember(dest => dest.ImageLink, opt => opt.Ignore())   
            //    .ForMember(dest => dest.FileUrl, opt => opt.Ignore())     
            //    .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));
            //CreateMap<UpdateSliderImageDto, Image>()
            //    .ForMember(dest => dest.ImageLink, opt => opt.Ignore())  
            //    .ForMember(dest => dest.FileUrl, opt => opt.Ignore());
            //CreateMap<DeleteSliderImageDto, Image>()
            //    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            //    .ForMember(dest => dest.SliderId, opt => opt.MapFrom(src => src.SliderId));



            //// Product
            //CreateMap<CreateProductDto, Product>()
            //    .ForMember(dest => dest.Images, opt => opt.Ignore())
            //    .ForMember(dest => dest.Slug, opt => opt.Ignore())
            //    .ForMember(dest => dest.RealSoldCount, opt => opt.Ignore())
            //    .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            //    .ForMember(dest => dest.Discount, opt => opt.Ignore()) // ❗ مهم
            //    .AfterMap((src, dest, context) =>
            //    {
            //        if (src.Discount != null)
            //        {
            //            dest.Discount = context.Mapper.Map<Discount>(src.Discount);
            //        }
            //    });

            //CreateMap<UpdateProductDto, Product>()
            //    .ForMember(dest => dest.Images, opt => opt.Ignore())
            //    .ForMember(dest => dest.Slug, opt => opt.Ignore())
            //    .ForMember(dest => dest.RealSoldCount, opt => opt.Ignore())
            //    .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            //    .ForMember(dest => dest.Discount, opt => opt.Ignore());
            //CreateMap<Product, ProductDto>()
            //   .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
            //   .ForMember(dest => dest.DiscountedPrice, opt => opt.Ignore())
            //   .ForMember(dest => dest.ReviewCount, opt => opt.Ignore())    
            //   .ForMember(dest => dest.MainRating, opt => opt.Ignore())     
            //   .AfterMap((src, dest) =>
            //   {
            //       //  Image
            //       var activeImage = src.Images.FirstOrDefault(i => i.IsActive);
            //       dest.ImageUrl = activeImage?.ImageLink ?? string.Empty;

            //       //  Discount
            //       if (src.Discount != null && src.Discount.IsActive &&
            //           src.Discount.StartDate <= DateTime.UtcNow &&
            //           src.Discount.EndDate >= DateTime.UtcNow)
            //       {
            //           dest.DiscountedPrice = src.Discount.DiscountType == DiscountType.Percentage
            //               ? src.Price - (src.Price * src.Discount.Value / 100)
            //               : src.Price - src.Discount.Value;
            //       }
            //       else
            //       {
            //           dest.DiscountedPrice = src.Price;
            //       }

            //       //  Review count
            //       dest.ReviewCount = src.Reviews?.Count ?? 0;

            //       //  Average rating
            //           dest.MainRating = (src.Reviews != null && src.Reviews.Any())
            //      ? (decimal)src.Reviews.Average(r => (int)r.Rating)
            //      : 0;

            //    });


            //CreateMap<Product, ProductDetailsDto>()
            //   .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            //   .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.Name))
            //   .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images))
            //   .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews))
            //   .ForMember(dest => dest.SoldCount, opt => opt.MapFrom(src => src.FakeSoldCount))
            //   .ForMember(dest => dest.DiscountedPrice, opt => opt.Ignore())
            //   .ForMember(dest => dest.DiscountType, opt => opt.Ignore())
            //   .ForMember(dest => dest.DiscountValue, opt => opt.Ignore())
            //   .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
            //   .ForMember(dest => dest.BrandId, opt => opt.MapFrom(src => src.BrandId))
            //   .AfterMap((src, dest) =>
            //   {
            //       if (src.Discount != null && src.Discount.IsActive &&
            //           src.Discount.StartDate <= DateTime.UtcNow &&
            //           src.Discount.EndDate >= DateTime.UtcNow)
            //       {
            //           dest.DiscountType = src.Discount.DiscountType;
            //           dest.DiscountValue = src.Discount.Value;

            //           dest.DiscountedPrice = src.Discount.DiscountType == DiscountType.Percentage
            //               ? src.Price - (src.Price * src.Discount.Value / 100)
            //               : src.Price - src.Discount.Value;
            //       }
            //       else
            //       {
            //           dest.DiscountedPrice = src.Price;
            //       }
            //   });

            //CreateMap<Product, ProductAdminDetailsDto>()
            //    .IncludeBase<Product, ProductDetailsDto>();
            //CreateMap<Image, ProductImageDto>()
            //    .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageLink));


            //// Discount
            //CreateMap<ProductDiscountDto, Discount>().ReverseMap();

            //// Review
            //CreateMap<Review, ProductReviewDto>()
            //    .ForMember(dest => dest.ReviewerName, opt => opt.MapFrom(src => $"{src.User.FirstName} {src.User.LastName}"));
            //CreateMap<CreateReviewDto, Review>();
            //CreateMap<UpdateReviewDto, Review>();
            //CreateMap<Review, ReviewDto>()
            //    .ForMember(dest => dest.ReviewerName, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName));

            //// Favorite   
            //CreateMap<Favorite, FavoriteDto>()
            //    .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product!.Name))
            //    .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src => src.Product!.Images.FirstOrDefault()!.ImageLink));
            //CreateMap<Favorite, CreateFavoriteDto>().ReverseMap();
            //CreateMap<Favorite, FavoriteAdminDto>()
            //    .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product!.Name))
            //    .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src =>
            //        src.Product!.Images.Any() ? src.Product.Images.First().ImageLink : null))
            //    .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User!.FirstName + " " + src.User.LastName))
            //    .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User!.Email));


            //// Coupon
            //CreateMap<Coupon, CouponDto>();
            //CreateMap<CreateCouponDto, Coupon>();
            //CreateMap<UpdateCouponDto, Coupon>();
            //CreateMap<Coupon, CouponWithUsersDto>()
            //    .ForMember(dest => dest.Users, opt => opt.MapFrom(src => src.UserCoupons));
            //CreateMap<Coupon, CouponDetailsDto>()
            //    .ForMember(dest => dest.UsedByUsers, opt => opt.MapFrom(src => src.UserCoupons));
            //CreateMap<UserCoupon, UserCouponDto>()
            //    .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            //    .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.FirstName} {src.User.LastName}" : ""))
            //    .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User != null ? src.User.Email : ""))
            //    .ForMember(dest => dest.UsedAt, opt => opt.MapFrom(src => src.UsedAt));
            //CreateMap<UserCoupon, CouponUsageDto>()
            //    .ForMember(dest => dest.CouponId, opt => opt.MapFrom(src => src.CouponId))
            //    .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Coupon != null ? src.Coupon.Code : ""))
            //    .ForMember(dest => dest.DiscountType, opt => opt.MapFrom(src => src.Coupon != null ? src.Coupon.DiscountType : default))
            //    .ForMember(dest => dest.DiscountValue, opt => opt.MapFrom(src => src.Coupon != null ? src.Coupon.DiscountValue : 0))
            //    .ForMember(dest => dest.UsedAt, opt => opt.MapFrom(src => src.UsedAt));
            //CreateMap<AppUser, UserWithCouponsDto>()
            //    .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
            //    .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? ""))
            //    .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName ?? ""))
            //    .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? ""))
            //    .ForMember(dest => dest.CouponsUsed, opt => opt.MapFrom(src => src.UserCoupons));


            //// DeliveryMethod
            //CreateMap<DeliveryMethod, DeliveryMethodDto>();
            //CreateMap<CreateDeliveryMethodDto, DeliveryMethod>();
            //CreateMap<UpdateDeliveryMethodDto, DeliveryMethod>();



            //// OrderItem 
            //CreateMap<CreateOrderItemDto, OrderItem>();
            //CreateMap<OrderItem, OrderItemSnapshotDto>()
            //   .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductNameSnapshot))
            //   .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src => src.ProductImageSnapshot));


            //// Order 
            //CreateMap<CreateOrderDto, Order>()
            //    .ForMember(dest => dest.Items, opt => opt.Ignore()) 
            //    .ForMember(dest => dest.OrderDate, opt => opt.Ignore())
            //    .ForMember(dest => dest.TotalAmount, opt => opt.Ignore())
            //    .ForMember(dest => dest.Status, opt => opt.Ignore())
            //    .ForMember(dest => dest.UserId, opt => opt.Ignore());
            //CreateMap<Order, OrderDto>()
            //    .ForMember(dest => dest.DeliveryMethod, opt => opt.MapFrom(src => src.DeliveryMethod != null ? src.DeliveryMethod.Name : ""));
            //    //.ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod.ToString()));
            //CreateMap<Order, OrderDetailsDto>()
            //    .ForMember(dest => dest.DeliveryMethod, opt => opt.MapFrom(src => src.DeliveryMethod != null ? src.DeliveryMethod.Name : ""))
            //    //.ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod.ToString()))
            //    .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address!.Street}, {src.Address.City}, {src.Address.Country}"))
            //    .ForMember(dest => dest.CouponCode, opt => opt.MapFrom(src => src.Coupon != null ? src.Coupon.Code : null))
            //    .ForMember(dest => dest.DiscountApplied, opt => opt.Ignore());
            //CreateMap<Order, UpdateOrderStatusDto>();
           
        }
    }
}
