using AutoMapper;
using Mine.StarterKit.Sample.Api.Controllers.Models;
using Mine.StarterKit.Sample.Application.DataTransfertObjects;

namespace Mine.StarterKit.Sample.Api.AutomapperProfiles
{
    public class PricerProfile : Profile
    {
        public PricerProfile() 
        { 
            CreateMap<CreatePricerModel, PricerDto>()
                .ConstructUsing(model => new PricerDto(model.Name, Guid.Empty));
            CreateMap<PricerDto, PricerModel>();
        }
    }
}
