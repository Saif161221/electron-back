using AutoMapper;
using Poktco.Core.DTOs.Slider;
using Poktco.Core.DTOs.SliderImag;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class SliderImageMappingProfile : Profile
    {
        public SliderImageMappingProfile() 
        {
            // SliderImage
            CreateMap<Image, SliderImageDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageLink));
            CreateMap<CreateSliderImageDto, Image>()
                .ForMember(dest => dest.ImageLink, opt => opt.Ignore())
                .ForMember(dest => dest.FileUrl, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));
            CreateMap<UpdateSliderImageDto, Image>()
                .ForMember(dest => dest.ImageLink, opt => opt.Ignore())
                .ForMember(dest => dest.FileUrl, opt => opt.Ignore());
            CreateMap<DeleteSliderImageDto, Image>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.SliderId, opt => opt.MapFrom(src => src.SliderId));

            CreateMap<Slider, SliderWithImagesDto>()
               .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images.Where(i => i.IsActive)));



        }
    }
}
