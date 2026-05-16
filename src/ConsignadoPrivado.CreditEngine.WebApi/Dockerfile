
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ConsignadoPrivado.CreditEngine.WebApi/ConsignadoPrivado.CreditEngine.WebApi.csproj", "src/ConsignadoPrivado.CreditEngine.WebApi/"]
COPY ["src/ConsignadoPrivado.CreditEngine.Application/ConsignadoPrivado.CreditEngine.Application.csproj", "src/ConsignadoPrivado.CreditEngine.Application/"]
COPY ["src/ConsignadoPrivado.CreditEngine.Domain/ConsignadoPrivado.CreditEngine.Domain.csproj", "src/ConsignadoPrivado.CreditEngine.Domain/"]
COPY ["src/ConsignadoPrivado.CreditEngine.IoC/ConsignadoPrivado.CreditEngine.IoC.csproj", "src/ConsignadoPrivado.CreditEngine.IoC/"]
COPY ["src/ConsignadoPrivado.CreditEngine.ORM/ConsignadoPrivado.CreditEngine.ORM.csproj", "src/ConsignadoPrivado.CreditEngine.ORM/"]
COPY ["src/ConsignadoPrivado.Common/ConsignadoPrivado.Common.csproj", "src/ConsignadoPrivado.Common/"]
RUN dotnet restore "./src/ConsignadoPrivado.CreditEngine.WebApi/ConsignadoPrivado.CreditEngine.WebApi.csproj"
COPY . .
WORKDIR "/src/src/ConsignadoPrivado.CreditEngine.WebApi"
RUN dotnet build "./ConsignadoPrivado.CreditEngine.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ConsignadoPrivado.CreditEngine.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConsignadoPrivado.CreditEngine.WebApi.dll"]
