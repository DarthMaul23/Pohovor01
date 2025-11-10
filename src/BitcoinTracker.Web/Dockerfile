# Stage 1: Runtime base
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80

# Stage 2: Build stage - use host architecture
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

# Copy project files
COPY ["src/BitcoinTracker.Web/BitcoinTracker.Web.csproj", "BitcoinTracker.Web/"]
COPY ["src/BitcoinTracker.Shared/BitcoinTracker.Shared.csproj", "BitcoinTracker.Shared/"]

# Restore with retry and no cache
RUN dotnet restore "BitcoinTracker.Web/BitcoinTracker.Web.csproj" --disable-parallel || \
    (sleep 2 && dotnet restore "BitcoinTracker.Web/BitcoinTracker.Web.csproj" --disable-parallel)

# Copy source code
COPY src/ .
WORKDIR "/src/BitcoinTracker.Web"

# Build
RUN dotnet build "BitcoinTracker.Web.csproj" -c Release -o /app/build --no-restore

# Stage 3: Publish
FROM build AS publish
RUN dotnet publish "BitcoinTracker.Web.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Stage 4: Final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BitcoinTracker.Web.dll"]
