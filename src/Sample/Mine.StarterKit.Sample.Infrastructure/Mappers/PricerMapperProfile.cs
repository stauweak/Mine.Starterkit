using AutoMapper;
using Mine.StarterKit.Sample.Application.DataTransfertObjects;
using Mine.StarterKit.Sample.Domain.Entities;

namespace Mine.StarterKit.Sample.Infrastructure.Mappers
{
    public class PricerMapperProfile : Profile
    {
        public PricerMapperProfile()
        {
            CreateMap<Pricer, PricerDto>();
            CreateMap<PricerDto, Pricer>();
        }
    }
}
