using Mine.StarterKit.Sample.Application.DataTransfertObjects;

namespace Mine.StarterKit.Sample.Application.ProviderInterfaces
{
    public interface IProductProvider : IProvider
    {
        Task CreateProductAsync(ProductDto product);

        Task<IList<ProductDto>> GetAllProductsByPricerAsync(Guid pricerId);

        Task<ProductDto> GetProductById(Guid productId);
    }
}
