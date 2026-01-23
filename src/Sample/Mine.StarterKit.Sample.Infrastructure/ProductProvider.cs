using AutoMapper;
using Mine.StarterKit.Sample.Application.DataTransfertObjects;
using Mine.StarterKit.Sample.Application.ProviderInterfaces;
using Mine.StarterKit.Sample.Domain.Entities;
using Mine.StarterKit.Sample.Infrastructure.Context;
using Mine.StarterKit.EntityFramework;
using Microsoft.Extensions.Logging;

namespace Mine.StarterKit.Sample.Infrastructure
{
    public class ProductProvider(
        IMapper mapper,
        IDataReader<Product> reader,
        IDataWriter<Product> writer) : IProductProvider
    {
        
        public IMapper Mapper { get; } = mapper ?? throw new ArgumentNullException(nameof(mapper));
        public IDataReader<Product> Reader { get; } = reader;
        public IDataWriter<Product> Writer { get; } = writer;

        public async Task CreateProductAsync(ProductDto product)
        {
            await Writer.CreateAsync(Mapper.Map<Product>(product));
        }

        public Task<IList<ProductDto>> GetAllProductsByPricerAsync(Guid pricerId)
        {
            return Task.FromResult(Reader.GetEntities()
                .Where(p => p.PricerId == pricerId)
                .Select(p => Mapper.Map<ProductDto>(p))
                .ToList() as IList<ProductDto>);
        }

        public async Task<ProductDto> GetProductById(Guid productId)
        {
            return Mapper.Map<ProductDto>(await Reader.GetByIdAsync(productId) ?? throw new ArgumentNullException(nameof(productId)));
        }
    }
}
