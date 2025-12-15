# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar proyectos y restaurar paquetes
COPY ["ConcertsManager.Api/ConcertsManager.Api.csproj", "ConcertsManager.Api/"]
COPY ["ConcertsManager.Application/ConcertsManager.Application.csproj", "ConcertsManager.Application/"]
COPY ["ConcertsManager.Domain/ConcertsManager.Domain.csproj", "ConcertsManager.Domain/"]
COPY ["ConcertsManager.Infrastructure/ConcertsManager.Infrastructure.csproj", "ConcertsManager.Infrastructure/"]

RUN dotnet restore "ConcertsManager.Api/ConcertsManager.Api.csproj"

# Copiar todo y publicar
COPY . .
WORKDIR "/src/ConcertsManager.Api"
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Habilitar Swagger
ENV ASPNETCORE_ENVIRONMENT=Development

EXPOSE 80
ENTRYPOINT ["dotnet", "ConcertsManager.Api.dll"]
