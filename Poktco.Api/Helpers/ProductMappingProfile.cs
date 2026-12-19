using AutoMapper;
using Poktco.Core.DTOs.Product;
using Poktco.Core.Enums;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile() 
        {
            // Product
            CreateMap<CreateProductDto, Product>()
                .ForMember(dest => dest.Images, opt => opt.Ignore())
                .ForMember(dest => dest.Slug, opt => opt.Ignore())
                .ForMember(dest => dest.RealSoldCount, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Discount, opt => opt.Ignore())
                .ForMember(dest => dest.FakeSoldCount, opt => opt.MapFrom(src => src.SoldCount))
                .AfterMap((src, dest, context) =>
                {
                    if (src.Discount != null)
                    {
                        dest.Discount = context.Mapper.Map<Discount>(src.Discount);
                    }
                });

            CreateMap<UpdateProductDto, Product>()
                .ForMember(dest => dest.FakeSoldCount, opt => opt.MapFrom(src => src.SoldCount))
                .ForMember(dest => dest.Images, opt => opt.Ignore())
                .ForMember(dest => dest.Slug, opt => opt.Ignore())
                .ForMember(dest => dest.RealSoldCount, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Discount, opt => opt.Ignore());
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.SoldCount, opt => opt.MapFrom(src => src.FakeSoldCount))
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.DiscountedPrice, opt => opt.Ignore())
                .ForMember(dest => dest.ReviewCount, opt => opt.Ignore())
                .ForMember(dest => dest.MainRating, opt => opt.Ignore())
                .ForMember(dest => dest.DiscountType, opt => opt.Ignore())
                .ForMember(dest => dest.DiscountValue, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    var activeImage = src.Images.FirstOrDefault(i => i.IsActive);
                    dest.ImageUrl = activeImage?.ImageLink ?? string.Empty;
               
                    if (src.Discount != null && src.Discount.IsActive &&
                        src.Discount.StartDate <= DateTime.UtcNow &&
                        src.Discount.EndDate >= DateTime.UtcNow)
                    {
                        dest.DiscountType = src.Discount.DiscountType;
                        dest.DiscountValue = src.Discount.Value;
               
                        dest.DiscountedPrice = src.Discount.DiscountType == DiscountType.Percentage
                            ? src.Price - (src.Price * src.Discount.Value / 100)
                            : src.Price - src.Discount.Value;
                    }
                    else
                    {
                        dest.DiscountedPrice = src.Price;
                    }
               
                    dest.ReviewCount = src.Reviews?.Count ?? 0;
                    dest.MainRating = (src.Reviews != null && src.Reviews.Any())
                        ? (decimal)src.Reviews.Average(r => (int)r.Rating)
                        : 0;
                });





            CreateMap<Product, ProductDetailsDto>()
                 .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                 .ForMember(dest => dest.DiscountedPrice, opt => opt.MapFrom(src =>
                     src.Discount != null && src.Discount.IsActive &&
                     src.Discount.StartDate <= DateTime.UtcNow && src.Discount.EndDate >= DateTime.UtcNow
                         ? (src.Discount.DiscountType == DiscountType.Percentage
                             ? src.Price - (src.Price * src.Discount.Value / 100)
                             : src.Price - src.Discount.Value)
                         : src.Price
                 ))
                 .ForMember(dest => dest.CategoryName,
                     opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                 .ForMember(dest => dest.BrandName,
                     opt => opt.MapFrom(src => src.Brand != null ? src.Brand.Name : string.Empty))
                 .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images))
                 .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews))
                 .ForMember(dest => dest.SoldCount, opt => opt.MapFrom(src => src.FakeSoldCount))
                 .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
                 .ForMember(dest => dest.BrandId, opt => opt.MapFrom(src => src.BrandId))
                 .ForMember(dest => dest.DiscountDto, opt => opt.MapFrom(src =>
                     src.Discount != null ? new ProductDiscountDto
                     {
                         DiscountType = src.Discount.DiscountType,
                         Value = src.Discount.Value,
                         StartDate = src.Discount.StartDate,
                         EndDate = src.Discount.EndDate,
                         IsActive = src.Discount.IsActive
                     } : new ProductDiscountDto()
                 ))
                 .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.Reviews != null ? src.Reviews.Count : 0))
                 .ForMember(dest => dest.MainRating, opt => opt.MapFrom(src =>
                     (src.Reviews != null && src.Reviews.Any())
                         ? (decimal)src.Reviews.Average(r => (int)r.Rating)
                         : 0
                 ));




            CreateMap<Product, ProductAdminDetailsDto>()
                .IncludeBase<Product, ProductDetailsDto>()
                .ForMember(dest => dest.RealSoldCount, opt => opt.MapFrom(src => src.RealSoldCount));
            CreateMap<Image, ProductImageDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageLink));

        }
    }
}
