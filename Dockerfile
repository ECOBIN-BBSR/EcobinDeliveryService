
# ==========================================
# Stage 1: Build
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy complete solution and referenced projects
COPY . .

# Restore NuGet dependencies
RUN dotnet restore "EcobinDeliveryService.Web/EcobinDeliveryService.Web.csproj"

# Build and publish the application
RUN dotnet publish "EcobinDeliveryService.Web/EcobinDeliveryService.Web.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# ==========================================
# Stage 2: Runtime
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Copy published application
COPY --from=build /app/publish .

# Application port
EXPOSE 10000

ENV ASPNETCORE_URLS=http://+:10000

# Start application
ENTRYPOINT ["dotnet", "EcobinDeliveryService.Web.dll"]
