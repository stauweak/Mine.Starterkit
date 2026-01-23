using Mine.StarterKit.Sample.Application.DataTransfertObjects;

namespace Mine.StarterKit.Sample.Application.ProviderInterfaces
{
    public interface IPricerProvider : IProvider
    {
        Task<Guid> CreatePricerAsync(PricerDto pricerDto);

        Task<PricerDto> GetPricerAsync(Guid pricerId);
    }
}
