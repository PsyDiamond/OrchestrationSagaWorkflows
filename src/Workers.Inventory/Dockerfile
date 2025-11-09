# build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# только csproj — для кеша
COPY Workers.Inventory/Workers.Inventory.csproj Workers.Inventory/
COPY Contracts/Contracts.csproj Contracts/
RUN dotnet restore Workers.Inventory/Workers.Inventory.csproj

# весь исходный код
COPY Workers.Inventory/ Workers.Inventory/
COPY Contracts/ Contracts/

WORKDIR /src/Workers.Inventory
RUN dotnet publish -c Release -o /app/publish

# runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8082
ENTRYPOINT ["dotnet", "Workers.Inventory.dll"]