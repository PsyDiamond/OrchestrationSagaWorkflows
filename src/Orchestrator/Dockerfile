# build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY Orchestrator/Orchestrator.csproj Orchestrator/
COPY Contracts/Contracts.csproj Contracts/

COPY Orchestrator/ Orchestrator/
COPY Contracts/ Contracts/
RUN dotnet restore Orchestrator/Orchestrator.csproj

WORKDIR /src/Orchestrator
RUN dotnet publish -c Release -o /app/publish

# runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8081

ENTRYPOINT ["dotnet", "Orchestrator.dll"]