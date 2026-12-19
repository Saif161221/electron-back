using AutoMapper;
using Poktco.Core.DTOs.HelpService;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class HelpServiceProfile : Profile
    {
        public HelpServiceProfile()
        {
            CreateMap<HelpService, HelpServiceDto>()
             .ForMember(dest => dest.ImageUrl,
                 opt => opt.MapFrom(src => src.Image != null ? src.Image.ImageLink : null));

            CreateMap<CreateHelpServiceDto, HelpService>();

            CreateMap<UpdateHelpServiceDto, HelpService>();
        }
    }
}
