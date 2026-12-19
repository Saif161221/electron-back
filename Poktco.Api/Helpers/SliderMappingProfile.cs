using AutoMapper;
using Poktco.Core.DTOs.Slider;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class SliderMappingProfile : Profile
    {
        public SliderMappingProfile() 
        {
            // Slider
            CreateMap<Slider, SliderDto>();
            CreateMap<CreateSliderDto, Slider>();
            CreateMap<UpdateSliderDto, Slider>();
        }
    }
}
