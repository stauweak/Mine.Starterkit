using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Mine.StarterKit.EntityFramework;
using Mine.StarterKit.EntityFramework.Extensions;
using Mine.StarterKit.Extensions;

namespace Mine.StarterKit.UnitTests
{
    public class ServiceCollectionTests
    {
        [Fact]
        public void CheckIfTypesAreRegistered()
        {
            var serviceCollection = new ServiceCollection();

            serviceCollection
                .AddStarterKitContracts()
                .AddEntityFramework<DumbContext>();

            var servicesEnumerator = serviceCollection.GetEnumerator();

            var servicesList = new List<ServiceDescriptor>();
            while (servicesEnumerator.MoveNext())
            {
                servicesList.Add(servicesEnumerator.Current);
            }

            servicesList.Should()
                .Contain(serviceDescriptor =>
                    serviceDescriptor.ServiceType == typeof(IDataReader<DumbEntity>)
                    && serviceDescriptor.ImplementationType == typeof(DataRepository<DumbEntity, DumbContext>))
            .And.Contain(serviceDescriptor =>
                serviceDescriptor.ServiceType == typeof(IDataWriter<DumbEntity>)
                && serviceDescriptor.ImplementationType == typeof(DataRepository<DumbEntity, DumbContext>))
            .And.Contain(serviceDescriptor =>
                serviceDescriptor.ServiceType == typeof(IDataDeleter<DumbEntity>)
                && serviceDescriptor.ImplementationType == typeof(DataRepository<DumbEntity, DumbContext>))
            .And.Contain(serviceDescriptor =>
                serviceDescriptor.ServiceType == typeof(IDumbService)
                && serviceDescriptor.ImplementationType == typeof(DumbService));

        }
    }
}