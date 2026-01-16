FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["RestaurantCRM.Auth.csproj", "./"]
RUN dotnet restore "RestaurantCRM.Auth.csproj"
COPY . .
RUN dotnet build "RestaurantCRM.Auth.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "RestaurantCRM.Auth.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "RestaurantCRM.Auth.dll"]
