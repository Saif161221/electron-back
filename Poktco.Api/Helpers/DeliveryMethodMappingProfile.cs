using AutoMapper;
using Poktco.Core.DTOs.DeliveryMethod;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class DeliveryMethodMappingProfile : Profile
    {
        public DeliveryMethodMappingProfile() 
        {
            // DeliveryMethod
            CreateMap<DeliveryMethod, DeliveryMethodDto>();
            CreateMap<CreateDeliveryMethodDto, DeliveryMethod>();
            CreateMap<UpdateDeliveryMethodDto, DeliveryMethod>();

        }
    }
}
