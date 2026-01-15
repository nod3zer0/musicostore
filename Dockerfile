ARG DOTNET_VERSION=8.0

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
WORKDIR /src

COPY MusicoStore.sln ./
COPY WebAPI/MusicoStore.csproj WebAPI/
COPY MusicoStore.Web/MusicoStore.Web.csproj MusicoStore.Web/

COPY Common/Common.csproj Common/
COPY DataAccessLayer/DataAccessLayer.csproj DataAccessLayer/
COPY DAL.SQLite.Migrations/DAL.SQLite.Migrations.csproj DAL.SQLite.Migrations/
COPY DAL.MSSQL.Migrations/DAL.MSSQL.Migrations.csproj DAL.MSSQL.Migrations/
COPY Infrastructure/Infrastructure.csproj Infrastructure/
COPY BusinessLayer/BusinessLayer.csproj BusinessLayer/
COPY Tests/Tests.csproj Tests/

RUN dotnet restore MusicoStore.sln

COPY . .

FROM build AS publish-api
RUN dotnet publish WebAPI/MusicoStore.csproj -c Release -o /app/api --no-restore

FROM build AS publish-web
RUN dotnet publish MusicoStore.Web/MusicoStore.Web.csproj -c Release -o /app/web --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS api
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=publish-api /app/api ./
ENTRYPOINT ["dotnet", "MusicoStore.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS web
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=publish-web /app/web ./
ENTRYPOINT ["dotnet", "MusicoStore.Web.dll"]
