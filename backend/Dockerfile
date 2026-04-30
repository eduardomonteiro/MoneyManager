FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["DigitalWallet.API/DigitalWallet.API.csproj", "DigitalWallet.API/"]
COPY ["DigitalWallet.Application/DigitalWallet.Application.csproj", "DigitalWallet.Application/"]
COPY ["DigitalWallet.Infrastructure/DigitalWallet.Infrastructure.csproj", "DigitalWallet.Infrastructure/"]
COPY ["DigitalWallet.Domain/DigitalWallet.Domain.csproj", "DigitalWallet.Domain/"]
RUN dotnet restore "DigitalWallet.API/DigitalWallet.API.csproj"
COPY . .
WORKDIR "/src/DigitalWallet.API"
RUN dotnet build "DigitalWallet.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DigitalWallet.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DigitalWallet.API.dll"]
