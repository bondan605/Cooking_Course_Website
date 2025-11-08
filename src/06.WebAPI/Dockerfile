# Use official .NET 9.0 runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80

# Install tools untuk health checks
RUN apt-get update && \
    apt-get install -y curl wget && \
    rm -rf /var/lib/apt/lists/*

# Use SDK image to build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files
COPY ["src/06.WebAPI/MyApp.WebAPI.csproj", "src/06.WebAPI/"]
COPY ["src/01.Base/MyApp.Base.csproj", "src/01.Base/"]
COPY ["src/02.Domain/MyApp.Domain.csproj", "src/02.Domain/"]
COPY ["src/03.Shared/MyApp.Shared.csproj", "src/03.Shared/"]
COPY ["src/04.Application/MyApp.Application.csproj", "src/04.Application/"]
COPY ["src/05.Infrastructure/MyApp.Infrastructure.csproj", "src/05.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/06.WebAPI/MyApp.WebAPI.csproj"

# Copy source code
COPY src/01.Base src/01.Base/
COPY src/02.Domain src/02.Domain/
COPY src/03.Shared src/03.Shared/
COPY src/04.Application src/04.Application/
COPY src/05.Infrastructure src/05.Infrastructure/
COPY src/06.WebAPI src/06.WebAPI/

# Build
WORKDIR "/src/src/06.WebAPI"
RUN dotnet build "MyApp.WebAPI.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "MyApp.WebAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Build runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Create directories
RUN mkdir -p /app/logs && \
    chmod 755 /app/logs

# Environment variables untuk custom domain support
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
ENV ASPNETCORE_ENVIRONMENT=Development

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
    CMD curl -f http://localhost:80/health || exit 1

ENTRYPOINT ["dotnet", "MyApp.WebAPI.dll"]