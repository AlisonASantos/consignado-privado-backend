
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ConsignadoPrivado.Eligibility.WebApi/ConsignadoPrivado.Eligibility.WebApi.csproj", "src/ConsignadoPrivado.Eligibility.WebApi/"]
COPY ["src/ConsignadoPrivado.Eligibility.Application/ConsignadoPrivado.Eligibility.Application.csproj", "src/ConsignadoPrivado.Eligibility.Application/"]
COPY ["src/ConsignadoPrivado.Eligibility.Domain/ConsignadoPrivado.Eligibility.Domain.csproj", "src/ConsignadoPrivado.Eligibility.Domain/"]
COPY ["src/ConsignadoPrivado.Eligibility.IoC/ConsignadoPrivado.Eligibility.IoC.csproj", "src/ConsignadoPrivado.Eligibility.IoC/"]
COPY ["src/ConsignadoPrivado.Eligibility.ORM/ConsignadoPrivado.Eligibility.ORM.csproj", "src/ConsignadoPrivado.Eligibility.ORM/"]
COPY ["src/ConsignadoPrivado.Common/ConsignadoPrivado.Common.csproj", "src/ConsignadoPrivado.Common/"]
RUN dotnet restore "./src/ConsignadoPrivado.Eligibility.WebApi/ConsignadoPrivado.Eligibility.WebApi.csproj"
COPY . .
WORKDIR "/src/src/ConsignadoPrivado.Eligibility.WebApi"
RUN dotnet build "./ConsignadoPrivado.Eligibility.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ConsignadoPrivado.Eligibility.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConsignadoPrivado.Eligibility.WebApi.dll"]
