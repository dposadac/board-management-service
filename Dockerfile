# Situado en la raiz y no en src/Kanban.Api porque el contexto de compilacion necesita ver
# Directory.Packages.props, Directory.Build.props, .editorconfig, stylecop.json y global.json.

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copiar primero los manifiestos y restaurar aprovecha la cache de capas de Docker: el
# restore solo se repite cuando cambian las dependencias, no en cada cambio de codigo.
COPY global.json Directory.Packages.props Directory.Build.props stylecop.json ./
COPY src/Kanban.Domain/Kanban.Domain.csproj src/Kanban.Domain/
COPY src/Kanban.Application/Kanban.Application.csproj src/Kanban.Application/
COPY src/Kanban.Infrastructure/Kanban.Infrastructure.csproj src/Kanban.Infrastructure/
COPY src/Kanban.Api/Kanban.Api.csproj src/Kanban.Api/
RUN dotnet restore src/Kanban.Api/Kanban.Api.csproj

COPY .editorconfig ./
COPY src/ src/
RUN dotnet publish src/Kanban.Api/Kanban.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Usuario sin privilegios: la imagen de runtime ya provee el usuario `app` (uid 1654).
USER app

COPY --from=build --chown=app:app /app ./

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "Kanban.Api.dll"]
