# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

# App runs from /app inside the container
WORKDIR /app

# Expose the port the app listens on inside the container
EXPOSE 8080

# Make Kestrel listen on port 8080
# You can also use the ASPNETCORE_URLS="http://+:8080"
ENV ASPNETCORE_HTTP_PORTS=8080

# HEALTHCHECK needs an HTTP client. We'll install curl
USER root
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* 

# Switch back to non-root user ("app") provided by the .NET image
USER app

# Docker will call this periodically; if it fails, the container is deemed "unhealthy".
# We hit /health (liveness) because it's fast and shouldn't depend on BD.
HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
  CMD curl -fsS http://localhost:8080/health || exit 1
  
 # ---------------------------------------------------------
 # BUILD STAGE
 # - Uses SDK image to restore and build
 # ---------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore as distinct layers
COPY ["SampleApiDocker.csproj", "./"]
RUN dotnet restore "./SampleApiDocker.csproj"

# Copy everything else and build
COPY . ./
RUN dotnet build "./SampleApiDocker.csproj" -c Release -o /app/build


 # ---------------------------------------------------------
 # PUBLISH STAGE
 # - Produces the published output (trimmed for deployment)
 # ---------------------------------------------------------
FROM build AS publish
RUN dotnet publish "./SampleApiDocker.csproj" -c Release -o /app/publish /p:UseAppHost=false --self-contained false
    # -r linux-x64 -p:PublishTrimmed=true 


# ---------------------------------------------------------
# FINAL STAGE
# - Copies the published output to the base image and sets entrypoint
# ---------------------------------------------------------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SampleApiDocker.dll"]