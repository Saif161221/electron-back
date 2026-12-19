using AutoMapper;
using Poktco.Core.DTOs.FixedPage;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class FixedPageMappingProfile : Profile
    {
        public FixedPageMappingProfile()
        {
            CreateMap<FixedPage, FixedPageDto>();

            CreateMap<CreateFixedPageDto, FixedPage>();
            CreateMap<UpdateFixedPageDto, FixedPage>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()); 
        }
    }
}
