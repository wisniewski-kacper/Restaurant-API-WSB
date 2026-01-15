FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/RestaurantCRM.Api/RestaurantCRM.Api.csproj", "RestaurantCRM.Api/"]
RUN dotnet restore "RestaurantCRM.Api/RestaurantCRM.Api.csproj"

COPY src/RestaurantCRM.Api/ RestaurantCRM.Api/
WORKDIR "/src/RestaurantCRM.Api"
RUN dotnet build "RestaurantCRM.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "RestaurantCRM.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RestaurantCRM.Api.dll"]
