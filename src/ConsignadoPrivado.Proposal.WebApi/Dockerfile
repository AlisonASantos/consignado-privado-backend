
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ConsignadoPrivado.Proposal.WebApi/ConsignadoPrivado.Proposal.WebApi.csproj", "src/ConsignadoPrivado.Proposal.WebApi/"]
COPY ["src/ConsignadoPrivado.Proposal.Application/ConsignadoPrivado.Proposal.Application.csproj", "src/ConsignadoPrivado.Proposal.Application/"]
COPY ["src/ConsignadoPrivado.Proposal.Domain/ConsignadoPrivado.Proposal.Domain.csproj", "src/ConsignadoPrivado.Proposal.Domain/"]
COPY ["src/ConsignadoPrivado.Proposal.IoC/ConsignadoPrivado.Proposal.IoC.csproj", "src/ConsignadoPrivado.Proposal.IoC/"]
COPY ["src/ConsignadoPrivado.Proposal.ORM/ConsignadoPrivado.Proposal.ORM.csproj", "src/ConsignadoPrivado.Proposal.ORM/"]
COPY ["src/ConsignadoPrivado.Common/ConsignadoPrivado.Common.csproj", "src/ConsignadoPrivado.Common/"]
RUN dotnet restore "./src/ConsignadoPrivado.Proposal.WebApi/ConsignadoPrivado.Proposal.WebApi.csproj"
COPY . .
WORKDIR "/src/src/ConsignadoPrivado.Proposal.WebApi"
RUN dotnet build "./ConsignadoPrivado.Proposal.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ConsignadoPrivado.Proposal.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConsignadoPrivado.Proposal.WebApi.dll"]
