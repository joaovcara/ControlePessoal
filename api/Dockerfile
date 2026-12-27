FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY api/Api/Api.csproj api/Api/
COPY api/Core/Core.csproj api/Core/
RUN dotnet restore api/Api/Api.csproj

COPY api/ api/
WORKDIR /src/api/Api
RUN dotnet publish Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS production
LABEL org.opencontainers.image.title="ControlePessoal.API"
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "Api.dll"]
