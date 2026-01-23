using Mine.StarterKit.Sample.Api;
using Mine.StarterKit.Sample.Api.Controllers.Models;
using Mine.StarterKit.Sample.Infrastructure.Context;
using Mine.StarterKit.Tests;
using FluentAssertions;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Json;

namespace Mine.StarterKit.Sample.Tests
{
    public class ApiTests(TestWebApplicationFactory<Program, SampleContext> testWebApplicationFactory) : IClassFixture<TestWebApplicationFactory<Program, SampleContext>>
    {
        private readonly TestWebApplicationFactory<Program, SampleContext> _testWebApplicationFactory = testWebApplicationFactory ?? throw new ArgumentNullException(nameof(testWebApplicationFactory));

        [Fact]
        public async Task SampleApiTest()
        {
            //Arrange
            var client = _testWebApplicationFactory.CreateClient();

            var pricerToCreate = new CreatePricerModel
            {
                Name = "Test"
            };

            //Act 
            var postResponse = await client.PostAsync("api/Pricer", JsonContent.Create(pricerToCreate));

            //Assert
            postResponse.StatusCode.Should().Be(HttpStatusCode.Created);

            var getResponse = await client.GetAsync(postResponse.Headers.Location);

            getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var pricerModel = JsonConvert.DeserializeObject<PricerModel>(await getResponse.Content.ReadAsStringAsync());

            pricerModel.Should().NotBeNull();

            if (pricerModel == null)
            {
                throw new NullReferenceException(nameof(pricerModel));
            }

            postResponse.Headers.Location?.Query.Should().Contain(pricerModel.Id.ToString());

            pricerModel.Name.Should().Be(pricerToCreate.Name);
        }
    }
}