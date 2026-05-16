
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ConsignadoPrivado.Agreement.WebApi/ConsignadoPrivado.Agreement.WebApi.csproj", "src/ConsignadoPrivado.Agreement.WebApi/"]
COPY ["src/ConsignadoPrivado.Agreement.Application/ConsignadoPrivado.Agreement.Application.csproj", "src/ConsignadoPrivado.Agreement.Application/"]
COPY ["src/ConsignadoPrivado.Agreement.Domain/ConsignadoPrivado.Agreement.Domain.csproj", "src/ConsignadoPrivado.Agreement.Domain/"]
COPY ["src/ConsignadoPrivado.Agreement.IoC/ConsignadoPrivado.Agreement.IoC.csproj", "src/ConsignadoPrivado.Agreement.IoC/"]
COPY ["src/ConsignadoPrivado.Agreement.ORM/ConsignadoPrivado.Agreement.ORM.csproj", "src/ConsignadoPrivado.Agreement.ORM/"]
COPY ["src/ConsignadoPrivado.Common/ConsignadoPrivado.Common.csproj", "src/ConsignadoPrivado.Common/"]
RUN dotnet restore "./src/ConsignadoPrivado.Agreement.WebApi/ConsignadoPrivado.Agreement.WebApi.csproj"
COPY . .
WORKDIR "/src/src/ConsignadoPrivado.Agreement.WebApi"
RUN dotnet build "./ConsignadoPrivado.Agreement.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ConsignadoPrivado.Agreement.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConsignadoPrivado.Agreement.WebApi.dll"]
