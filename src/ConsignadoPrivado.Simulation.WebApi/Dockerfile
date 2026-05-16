
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ConsignadoPrivado.Simulation.WebApi/ConsignadoPrivado.Simulation.WebApi.csproj", "src/ConsignadoPrivado.Simulation.WebApi/"]
COPY ["src/ConsignadoPrivado.Simulation.Application/ConsignadoPrivado.Simulation.Application.csproj", "src/ConsignadoPrivado.Simulation.Application/"]
COPY ["src/ConsignadoPrivado.Simulation.Domain/ConsignadoPrivado.Simulation.Domain.csproj", "src/ConsignadoPrivado.Simulation.Domain/"]
COPY ["src/ConsignadoPrivado.Simulation.IoC/ConsignadoPrivado.Simulation.IoC.csproj", "src/ConsignadoPrivado.Simulation.IoC/"]
COPY ["src/ConsignadoPrivado.Simulation.ORM/ConsignadoPrivado.Simulation.ORM.csproj", "src/ConsignadoPrivado.Simulation.ORM/"]
COPY ["src/ConsignadoPrivado.Common/ConsignadoPrivado.Common.csproj", "src/ConsignadoPrivado.Common/"]
RUN dotnet restore "./src/ConsignadoPrivado.Simulation.WebApi/ConsignadoPrivado.Simulation.WebApi.csproj"
COPY . .
WORKDIR "/src/src/ConsignadoPrivado.Simulation.WebApi"
RUN dotnet build "./ConsignadoPrivado.Simulation.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ConsignadoPrivado.Simulation.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConsignadoPrivado.Simulation.WebApi.dll"]
