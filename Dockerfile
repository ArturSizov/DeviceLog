# 1. Runtime base layer
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

# 2. Build Layer (SDK)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy the solution and project files to restore dependencies.
COPY ["DeviceLog.slnx", "./"]
COPY ["DeviceLog.Api/DeviceLog.Api.csproj", "DeviceLog.Api/"]
COPY ["DeviceLog.Application/DeviceLog.Application.csproj", "DeviceLog.Application/"]
COPY ["DeviceLog.Contracts/DeviceLog.Contracts.csproj", "DeviceLog.Contracts/"]
COPY ["DeviceLog.Domain/DeviceLog.Domain.csproj", "DeviceLog.Domain/"]
COPY ["DeviceLog.Infrastructure/DeviceLog.Infrastructure.csproj", "DeviceLog.Infrastructure/"]

RUN dotnet restore "DeviceLog.Api/DeviceLog.Api.csproj"

# Copy the source code and compile it.
COPY . .
WORKDIR "/src/DeviceLog.Api"
RUN dotnet build -c $BUILD_CONFIGURATION -o /app/build

# 3. Publication layer
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# 4. Final launch layer
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Install Kerberos library for PostgreSQL authentication
RUN apt-get update && apt-get install -y libgssapi-krb5-2 && rm -rf /var/lib/apt/lists/*

# Create non-root user for security
RUN useradd -m -s /bin/bash appuser && chown -R appuser:appuser /app
USER appuser

ENTRYPOINT ["dotnet", "DeviceLog.Api.dll"]