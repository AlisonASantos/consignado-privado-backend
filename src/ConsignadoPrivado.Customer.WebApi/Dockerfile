
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ConsignadoPrivado.Customer.WebApi/ConsignadoPrivado.Customer.WebApi.csproj", "src/ConsignadoPrivado.Customer.WebApi/"]
COPY ["src/ConsignadoPrivado.Customer.Application/ConsignadoPrivado.Customer.Application.csproj", "src/ConsignadoPrivado.Customer.Application/"]
COPY ["src/ConsignadoPrivado.Customer.Domain/ConsignadoPrivado.Customer.Domain.csproj", "src/ConsignadoPrivado.Customer.Domain/"]
COPY ["src/ConsignadoPrivado.Customer.IoC/ConsignadoPrivado.Customer.IoC.csproj", "src/ConsignadoPrivado.Customer.IoC/"]
COPY ["src/ConsignadoPrivado.Customer.ORM/ConsignadoPrivado.Customer.ORM.csproj", "src/ConsignadoPrivado.Customer.ORM/"]
COPY ["src/ConsignadoPrivado.Common/ConsignadoPrivado.Common.csproj", "src/ConsignadoPrivado.Common/"]
RUN dotnet restore "./src/ConsignadoPrivado.Customer.WebApi/ConsignadoPrivado.Customer.WebApi.csproj"
COPY . .
WORKDIR "/src/src/ConsignadoPrivado.Customer.WebApi"
RUN dotnet build "./ConsignadoPrivado.Customer.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ConsignadoPrivado.Customer.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConsignadoPrivado.Customer.WebApi.dll"]
