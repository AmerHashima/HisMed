# ================================
# Base runtime
# ================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# ================================
# Build stage
# ================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY . .

RUN dotnet publish "src/Hosts/HIS.Api/HIS.Api.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

# ================================
# Final image
# ================================
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

RUN adduser --disabled-password --home /app --gecos '' appuser \
    && chown -R appuser /app

USER appuser

LABEL org.opencontainers.image.source="https://github.com/AmerHashima/HisMed"
LABEL org.opencontainers.image.description="Hospital Information System API (.NET 10)"
LABEL org.opencontainers.image.licenses="MIT"

ENTRYPOINT ["dotnet", "HIS.Api.dll"]
