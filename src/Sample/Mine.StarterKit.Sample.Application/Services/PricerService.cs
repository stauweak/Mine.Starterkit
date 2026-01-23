using Mine.StarterKit.Sample.Application.DataTransfertObjects;
using Mine.StarterKit.Sample.Application.ProviderInterfaces;

namespace Mine.StarterKit.Sample.Application.Services
{
    public class PricerService(IPricerProvider pricerProvider) : IService
    {
        public IPricerProvider PricerProvider { get; } = pricerProvider ?? throw new ArgumentNullException(nameof(pricerProvider));

        public async Task<Guid> CreatePricerAsync(PricerDto pricer)
        {
            return await PricerProvider.CreatePricerAsync(pricer);
        }

        public async Task<PricerDto> GetPricerAsync(Guid id)
        {
            return await PricerProvider.GetPricerAsync(id);
        }
    }
}
