# Consultez https://aka.ms/customizecontainer pour savoir comment personnaliser votre conteneur de débogage et comment Visual Studio utilise ce Dockerfile pour générer vos images afin d’accélérer le débogage.

# Cet index est utilisé lors de l’exécution à partir de VS en mode rapide (par défaut pour la configuration de débogage)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Cette phase est utilisée pour générer le projet de service
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Sample/Mine.StarterKit.Sample.Api/Mine.StarterKit.Sample.Api.csproj", "src/Sample/Mine.StarterKit.Sample.Api/"]
COPY ["src/Sample/Mine.StarterKit.Sample.Application/Mine.StarterKit.Sample.Application.csproj", "src/Sample/Mine.StarterKit.Sample.Application/"]
COPY ["src/Sample/Mine.StarterKit.Sample.Domain/Mine.StarterKit.Sample.Domain.csproj", "src/Sample/Mine.StarterKit.Sample.Domain/"]
RUN dotnet restore "./src/Sample/Mine.StarterKit.Sample.Api/Mine.StarterKit.Sample.Api.csproj"
COPY . .
WORKDIR "/src/src/Sample/Mine.StarterKit.Sample.Api"
RUN dotnet build "./Mine.StarterKit.Sample.Api.csproj" -c "$BUILD_CONFIGURATION" -o /app/build

# Cette étape permet de publier le projet de service à copier dans la phase finale
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Mine.StarterKit.Sample.Api.csproj" -c "$BUILD_CONFIGURATION" -o /app/publish /p:UseAppHost=false

# Cette phase est utilisée en production ou lors de l’exécution à partir de VS en mode normal (par défaut quand la configuration de débogage n’est pas utilisée)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Mine.StarterKit.Sample.Api.dll"]