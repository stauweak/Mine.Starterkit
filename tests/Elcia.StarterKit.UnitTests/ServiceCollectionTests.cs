using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Mine.StarterKit.EntityFramework;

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
                .AddEntityFramework<DumbDbContext>();

            var servicesEnumerator = serviceCollection.GetEnumerator();

            var servicesList = new List<ServiceDescriptor>();
            while (servicesEnumerator.MoveNext())
            {
                servicesList.Add(servicesEnumerator.Current);
            }

            servicesList.Should()
                .Contain(serviceDescriptor =>
                    serviceDescriptor.ServiceType == typeof(IDataReader<DumbEntity>)
                    && serviceDescriptor.ImplementationType == typeof(DataRepository<DumbEntity, DumbDbContext>))
            .And.Contain(serviceDescriptor =>
                serviceDescriptor.ServiceType == typeof(IDataWriter<DumbEntity>)
                && serviceDescriptor.ImplementationType == typeof(DataRepository<DumbEntity, DumbDbContext>))
            .And.Contain(serviceDescriptor =>
                serviceDescriptor.ServiceType == typeof(IDataDeleter<DumbEntity>)
                && serviceDescriptor.ImplementationType == typeof(DataRepository<DumbEntity, DumbDbContext>))
            .And.Contain(serviceDescriptor =>
                serviceDescriptor.ServiceType == typeof(IDumbService)
                && serviceDescriptor.ImplementationType == typeof(DumbService))
            .And.Contain(serviceDescriptor =>
                serviceDescriptor.ServiceType == typeof(IDumbProvider)
                && serviceDescriptor.ImplementationType == typeof(DumbProvider))
            .And.Contain(serviceDescriptor =>
                serviceDescriptor.ServiceType == typeof(DumbServiceWIthoutInterface))
            .And.NotContain(serviceDescriptor =>
                serviceDescriptor.ServiceType == typeof(IDumbServiceWitoutImplementation));
        }
    }
}