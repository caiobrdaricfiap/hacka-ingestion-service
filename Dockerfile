# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files for layer caching
COPY ["FIAP.Ingestao.API/FIAP.Ingestao.API.csproj", "FIAP.Ingestao.API/"]
COPY ["FIAP.Ingestao.Application/FIAP.Ingestao.Application.csproj", "FIAP.Ingestao.Application/"]
COPY ["FIAP.Ingestao.Domain/FIAP.Ingestao.Domain.csproj", "FIAP.Ingestao.Domain/"]
COPY ["FIAP.Ingestao.Infrastructure/FIAP.Ingestao.Infrastructure.csproj", "FIAP.Ingestao.Infrastructure/"]

# Restore
RUN dotnet restore "FIAP.Ingestao.API/FIAP.Ingestao.API.csproj"

# Copy source code
COPY . .

# Build
WORKDIR "/src/FIAP.Ingestao.API"
RUN dotnet build "FIAP.Ingestao.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "FIAP.Ingestao.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Install curl for health check
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Create non-root user (compatível)
RUN apt-get update \
    && apt-get install -y --no-install-recommends passwd \
    && useradd -m appuser \
    && rm -rf /var/lib/apt/lists/*

# Copy application
COPY --from=publish /app/publish .

# Set permissions
RUN chown -R appuser:appuser /app

# Use non-root user
USER appuser

# Expose port
EXPOSE 80

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD curl -f http://localhost:80/api/v1/health || exit 1

# Entrypoint
ENTRYPOINT ["dotnet", "FIAP.Ingestao.API.dll"]
