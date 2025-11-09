# build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# только csproj — для кеша
COPY Workers.Email/Workers.Email.csproj Workers.Email/
COPY Contracts/Contracts.csproj Contracts/
RUN dotnet restore Workers.Email/Workers.Email.csproj

# весь исходный код
COPY Workers.Email/ Workers.Email/
COPY Contracts/ Contracts/

WORKDIR /src/Workers.Email
RUN dotnet publish -c Release -o /app/publish

# runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8084
ENTRYPOINT ["dotnet", "Workers.Email.dll"]