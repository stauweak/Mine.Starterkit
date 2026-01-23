# Test Framework for asp.net core Api and Razor

This framework is design to be used for api and razor testing.

It propose 2 customs **WebApplicationFactories** :
- TestWebApplicationFactory
- PlaywrightWebApplicationFactory

They both override **DbContext** and **DbConnection** to use InMemory database and make database/migrations testable in CI context.

You need to add like in this doc https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-8.0
this following code in your file Program.cs

```
public partial class Program { }
```


## TestWebApplicationFactory

You can see exemples on how to use it in Sample folder.

## PlaywrightWebApplicationFactory

how to use it:
https://github.com/donbavand/playwright-webapplicationfactory/blob/main/Playwright.App.Tests/BlazorUiTests.cs