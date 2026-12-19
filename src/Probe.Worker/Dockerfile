# Stage 1: build & publish using the .NET 10 SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy project files first so Docker caches dotnet restore
COPY src/Monitoring.Contracts/Monitoring.Contracts.csproj src/Monitoring.Contracts/
COPY src/Probe.Worker/Probe.Worker.csproj src/Probe.Worker/
RUN dotnet restore src/Probe.Worker/Probe.Worker.csproj

COPY src/Monitoring.Contracts/ src/Monitoring.Contracts/
COPY src/Probe.Worker/ src/Probe.Worker/
RUN dotnet publish src/Probe.Worker/Probe.Worker.csproj -c Release -o /app/publish --no-restore

# Stage 2: tiny runtime-only image (aspnet because Probe.Worker serves /metrics)
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Probe.Worker.dll"]