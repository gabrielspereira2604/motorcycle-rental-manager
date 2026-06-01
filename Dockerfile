FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

COPY MotorcycleRentalManager.sln .
COPY src/MotorcycleRentalManager.Api/*.csproj                   ./src/MotorcycleRentalManager.Api/
COPY src/MotorcycleRentalManager.Application/*.csproj           ./src/MotorcycleRentalManager.Application/
COPY src/MotorcycleRentalManager.Domain/*.csproj                ./src/MotorcycleRentalManager.Domain/
COPY src/MotorcycleRentalManager.Infrastructure/*.csproj        ./src/MotorcycleRentalManager.Infrastructure/

RUN dotnet restore

COPY src/ ./src/

RUN dotnet publish src/MotorcycleRentalManager.Api/MotorcycleRentalManager.Api.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "MotorcycleRentalManager.Api.dll"]
