FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["src/Devices.Api/Devices.Api.csproj", "Devices.Api/"]
COPY ["src/Devices.Application/Devices.Application.csproj", "Devices.Application/"]
COPY ["src/Devices.Domain/Devices.Domain.csproj", "Devices.Domain/"]
COPY ["src/Devices.Infrastructure/Devices.Infrastructure.csproj", "Devices.Infrastructure/"]

RUN dotnet restore "Devices.Api/Devices.Api.csproj"
COPY src/ .
RUN dotnet build "Devices.Api/Devices.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Devices.Api/Devices.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Devices.Api.dll"]
