using AutoMapper;
using Poktco.Core.DTOs.Product;
using Poktco.Core.DTOs.Review;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class ReviewMappingProfile : Profile
    {
        public ReviewMappingProfile() 
        {
            // Review
            CreateMap<Review, ProductReviewDto>()
                .ForMember(dest => dest.ReviewerName, opt => opt.MapFrom(src => $"{src.User.FirstName} {src.User.LastName}"))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId));
            CreateMap<CreateReviewDto, Review>();
            CreateMap<UpdateReviewDto, Review>();
            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.ReviewerName, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId));

        }
    }
}
