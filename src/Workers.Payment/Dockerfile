# build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# только csproj — для кеша
COPY Workers.Payment/Workers.Payment.csproj Workers.Payment/
COPY Contracts/Contracts.csproj Contracts/
RUN dotnet restore Workers.Payment/Workers.Payment.csproj

# весь исходный код
COPY Workers.Payment/ Workers.Payment/
COPY Contracts/ Contracts/

WORKDIR /src/Workers.Payment
RUN dotnet publish -c Release -o /app/publish

# runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8083
ENTRYPOINT ["dotnet", "Workers.Payment.dll"]