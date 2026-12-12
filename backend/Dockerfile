FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY QldaApi.csproj ./
RUN dotnet restore QldaApi.csproj

COPY . ./
RUN dotnet publish QldaApi.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./
USER $APP_UID
EXPOSE 5001

ENTRYPOINT ["dotnet", "QldaApi.dll"]
