using AutoMapper;
using Mine.StarterKit.Sample.Application.DataTransfertObjects;
using Mine.StarterKit.Sample.Application.ProviderInterfaces;
using Mine.StarterKit.Sample.Domain.Entities;
using Mine.StarterKit.EntityFramework;
using Microsoft.Extensions.Logging;

namespace Mine.StarterKit.Sample.Infrastructure
{
    public class PricerProvider(        
        ILogger<PricerProvider> logger, 
        IMapper mapper, 
        IDataWriter<Pricer> writer,
        IDataReader<Pricer> reader) : IPricerProvider
    {
        public ILogger<PricerProvider> Logger { get; } = logger ?? throw new ArgumentNullException(nameof(logger));
        public IMapper Mapper { get; } = mapper ?? throw new ArgumentNullException(nameof(mapper));
        public IDataWriter<Pricer> Writer { get; } = writer;
        public IDataReader<Pricer> Reader { get; } = reader;

        public async Task<Guid> CreatePricerAsync(PricerDto pricerDto)
        {
            var entity = Mapper.Map<Pricer>(pricerDto);
            await Writer.CreateAsync(entity);
            return entity.Id;
        }

        public async Task<PricerDto> GetPricerAsync(Guid pricerId)
        {
            var pricer = await Reader.GetByIdAsync(pricerId);

            return Mapper.Map<PricerDto>(pricer);
        }
    }
}
