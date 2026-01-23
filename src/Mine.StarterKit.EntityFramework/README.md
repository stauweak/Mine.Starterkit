# EntityFramework Core For Mine usage

Make EntityFramework Core usage easier, create and register everything on startup
It can apply migration but, not recommanding it. Use migration bundling in CI instead

## What's inside ?

- BaseEntity
- IDataReader of BaseEntity
- IDataWriter of BaseEntity
- IDataDeleter of BaseEntity
- DataRepository that implements all interfaces above
- AddEntityFramework for registration purpose
- SetupDatabase for migration purpose (better use this in dev only)

## How to use it ?

if I want to use a Postgresql RDBMS with ```Mine.StarterKit.EntityFramework.SqlServer``` package:

```
builder.Services.AddEntityFramework<SampleContext>(opt => opt.UsePostgres<SampleContext>(connectionString: connectionString));

```
for a AzureSql RDBMS with ```Mine.StarterKit.EntityFramework.SqlServer````package:

```
builder.Services.AddEntityFramework<SampleContext>(opt => opt.UseAzureSql<SampleContext>(connectionString: connectionString));

```

Then I want to setup my database I have to use this line after Build like this

```
var app = builder.Build();

app.Services.SetupDatabase<SampleContext>();
```
This will setup the database and apply migrations, you can specify if you want to apply Migrate or EnsureCreated with ```migrate:true```
