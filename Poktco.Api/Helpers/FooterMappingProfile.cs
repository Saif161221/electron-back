using AutoMapper;
using Poktco.Core.DTOs.Footer;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class FooterMappingProfile : Profile
    {
        public FooterMappingProfile()
        {
            CreateMap<CreateFooterDto, Footer>()
               .ForMember(dest => dest.IsAboutStoreEnabled, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.IsTaxNumberEnabled, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.IsFacebookEnabled, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.IsTwitterEnabled, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.IsInstagramEnabled, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.IsSnapchatEnabled, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.IsTikTokEnabled, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.IsYouTubeEnabled, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.IsLocationEnabled, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.IsAddressEnabled, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.IsPhoneEnabled, opt => opt.MapFrom(src => true))
               .ForMember(dest => dest.IsEmailEnabled, opt => opt.MapFrom(src => true));

            // Update
            CreateMap<UpdateFooterDto, Footer>().ReverseMap();
            CreateMap<FooterDto, Footer>().ReverseMap();

            // Toggle
            CreateMap<FooterToggleDto, Footer>().ReverseMap();
        }

    }
}
