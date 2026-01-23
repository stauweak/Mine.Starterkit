using Mine.StarterKit.Tests;
using System.Net.Http.Json;
using $ext_safeprojectname$.Controllers.v1.Models;
using $ext_safeprojectname$.Infrastructure.Context;

namespace $ext_safeprojectname$.Tests
{
    public class UnitTest1 : IClassFixture<TestWebApplicationFactory<Program, DomainContext>>
    {
        private readonly TestWebApplicationFactory<Program, DomainContext> _testWebApplicationFactory;

        public UnitTest1(TestWebApplicationFactory<Program, DomainContext> testWebApplicationFactory)
        {
            _testWebApplicationFactory = testWebApplicationFactory ?? throw new ArgumentNullException(nameof(testWebApplicationFactory));
        }

        [Fact]
        public async Task Test1()
        {
            var domain = new CreateDomainModel("toto");

            var client = _testWebApplicationFactory.CreateClient();

            var result = await client.PostAsync("Domain", JsonContent.Create(domain));

            var domainModel = await client.GetAsync(result.Headers.Location);
        }
    }
}