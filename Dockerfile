# ==========================================================
# Stage 1: Build & Publish (.NET 10 SDK)
# ==========================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj va restore truoc de tan dung Docker layer cache
COPY Paintball.csproj ./
RUN dotnet restore Paintball.csproj

# Copy ma nguon va publish ban Release
COPY . ./
RUN dotnet publish Paintball.csproj -c Release -o /app/publish --no-restore

# ==========================================================
# Stage 2: Runtime (ASP.NET Core 10 nhẹ & an toàn)
# ==========================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Cai curl gon nhe de phuc vu Docker HEALTHCHECK tai /health
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

ENV PORT=8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish ./

EXPOSE 8080

# Kiem tra suc khoe container dinh ky qua endpoint /health
HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
  CMD curl -fsS http://localhost:${PORT:-8080}/health || exit 1

ENTRYPOINT ["sh", "-c", "dotnet Paintball.dll --urls http://+:${PORT:-8080}"]
