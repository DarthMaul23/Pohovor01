# Stage 1: Runtime base
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80

# Stage 2: Build stage - use host architecture
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

# Copy project files
COPY ["src/BitcoinTracker.API/BitcoinTracker.API.csproj", "BitcoinTracker.API/"]
COPY ["src/BitcoinTracker.Shared/BitcoinTracker.Shared.csproj", "BitcoinTracker.Shared/"]

# Restore with retry and no cache
RUN dotnet restore "BitcoinTracker.API/BitcoinTracker.API.csproj" --disable-parallel || \
    (sleep 2 && dotnet restore "BitcoinTracker.API/BitcoinTracker.API.csproj" --disable-parallel)

# Copy source code
COPY src/ .
WORKDIR "/src/BitcoinTracker.API"

# Build
RUN dotnet build "BitcoinTracker.API.csproj" -c Release -o /app/build --no-restore

# Stage 3: Publish
FROM build AS publish
RUN dotnet publish "BitcoinTracker.API.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Stage 4: Final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BitcoinTracker.API.dll"]
