# Stage 1: build & publish using the .NET 10 SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy project files first so Docker caches dotnet restore
COPY src/Monitoring.Contracts/Monitoring.Contracts.csproj src/Monitoring.Contracts/
COPY src/Telemetry.Api/Telemetry.Api.csproj src/Telemetry.Api/
RUN dotnet restore src/Telemetry.Api/Telemetry.Api.csproj

COPY src/Monitoring.Contracts/ src/Monitoring.Contracts/
COPY src/Telemetry.Api/ src/Telemetry.Api/
RUN dotnet publish src/Telemetry.Api/Telemetry.Api.csproj -c Release -o /app/publish --no-restore

# Stage 2: tiny runtime-only image
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Telemetry.Api.dll"]