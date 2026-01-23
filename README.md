# Elcia.StarterKit

Elcia Framework

# Key Concepts

- Clean architecture 
![alt text](img/image.png)
- ORM: https://learn.microsoft.com/en-us/ef/core/
- UnitTesting: WebApplicationFactory
- Automapper (not really a concept but a used too)

# Elcia.StarterKit

## Types

- IProvider: Interfaces implemented in Infrastructure, have to represent what data you want to manipulate. Must be in Application Layer and implemented in Infrastructure layer.
- IService: Business Rules Service must be only used in Application and should use IProvider only. It's not mandatory to put interfaces between IService and implementation of the service.
- BaseEntity: Represent the common of a domain entity => an identity in Guid format.
- IDataReader: Interface that should be implemented to read an derived type of BaseEntity (maybe should be in Elcia.StarterKit.EntityFramework).
 - IDataWriter: Interface that should be implemented to create or update an derived type of BaseEntity (maybe should be in Elcia.StarterKit.EntityFramework).
 - IDataDeleter: Interface that should be implemented to delete an derived type of BaseEntity (maybe should be in Elcia.StarterKit.EntityFramework).

## AddStarterKitContracts

IServiceCollection extension to register all interfaces and implementation to make dependency injection work fine.
it register: 
- All Services even if they depends on IService directly or if they use a specific interface.
- All Providers with their interface
- All Automapper profiles

# Elcia.StaterKit.EntityFramework


## Types

- DataRepository: Defines CRUD actions for an Entity (GetById, Create, Update, Delete, GetAll) and a method for complexes actions within a transaction.

## AddEntityFramework

IServiceCollection extension to register all types to make EntityFramework works

## SetupDatabase

IServiceProvider extension to setup database for use.

# Elcia.StarterKit.Tests

## Types 

- TestWebApplicationFactory: It replace Sql server provider with a Sqlite provider that can be used in memory for testing purpose. In memory database makes intergration tests executable in CI wihtout setting up an infrastructure.
- PlaywrightWebApplicationFactory: derived from TestWebApplicationFactory but add routing to make playwright tests for razor/blazor apps.

# Getting Started 

https://dev.azure.com/elcia/Tech/_git/Elcia.StarterKit?path=/src/Sample

Install dotnet-ef Tool
```
dotnet tool install --global dotnet-ef
```
https://learn.microsoft.com/en-us/ef/core/get-started/overview/install

Connect to feed "ELCIA" with source=https://pkgs.dev.azure.com/elcia/_packaging/ELCIA/nuget/v3/index.json

In your program file: 
```
using Elcia.StarterKit;
using Elcia.StarterKit.Sample.Infrastructure.Context;
using Elcia.StaterKit.EntityFramework;

{+}builder.Services.AddStarterKitContracts();

{+}builder.Services.AddEntityFramework<SampleContext>(
    builder.Configuration.GetConnectionString("SampleContext") ?? throw new ArgumentNullException("ConnectionString"));

var app = builder.Build();

{+}app.Services.SetupDatabase<SampleContext>();

{+}public partial class Program { }
```

##How to declare Entities

```
public class Pricer : BaseEntity
{
    [StringLength(250)]
    public string Name { get; set; } = string.Empty;

    public IList<Product> Products { get; set; } = [];
}
```


## How to declare Providers 

```
public class PricerProvider : DataRepository<Pricer, SampleContext>, IPricerProvider 
{
    public PricerProvider(SampleContext context, ILogger<PricerProvider> logger, IMapper mapper) : base(context, logger)
    {
        Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public IMapper Mapper { get; }

    public async Task<Guid> CreatePricerAsync(PricerDto pricer)
    {
        var entity = Mapper.Map<Pricer>(pricer);
        await CreateAsync(entity);
        return entity.Id;
    }

    public async Task<PricerDto> GetPricerAsync(Guid pricerId)
    {
        var pricer = await GetByIdAsync(pricerId);

        return Mapper.Map<PricerDto>(pricer);
    }
}
```

## How to test your API

```
public class ApiTests : IClassFixture<TestWebApplicationFactory<Program, SampleContext>>
{
    private readonly TestWebApplicationFactory<Program, SampleContext> _testWebApplicationFactory;

    public ApiTests(TestWebApplicationFactory<Program, SampleContext> testWebApplicationFactory)
    {
        _testWebApplicationFactory = testWebApplicationFactory ?? throw new ArgumentNullException(nameof(testWebApplicationFactory));
    }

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
```

That's almost all, setup your docker-compose and your database connection string and your app is ready to run.

## Templates 

Solution template is available for .NET 8 at this location Templates/Net8/VisualStudioFiles
You have to copy TemplateSolutionCleanArchitecture_Net8 folder into Studio 2022/Templates/ProjectTemplates

Then you can create a new solution using this template like in the following image:
![Create Project](img/image-1.png)

It will create all projects like this:
![Complete solution](img/image-2.png)

All dependencies will be set and namespace moved to the solution name.
Becareful, docker-compose won't be setup, you have to add it afterward.

Mind updating packages after creating the solution.

### How to maintain Templates

Follow this documenation [Template readme](#TemplateReadme.md)
