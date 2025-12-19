# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["SEP490_G161_Fall2025_HRMS_FE/SEP490_G161_Fall2025_HRMS_FE.csproj", "SEP490_G161_Fall2025_HRMS_FE/"]
RUN dotnet restore "SEP490_G161_Fall2025_HRMS_FE/SEP490_G161_Fall2025_HRMS_FE.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/SEP490_G161_Fall2025_HRMS_FE"
RUN dotnet build "SEP490_G161_Fall2025_HRMS_FE.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "SEP490_G161_Fall2025_HRMS_FE.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install dependencies for System.Drawing
RUN apt-get update && \
    apt-get install -y libgdiplus libc6-dev && \
    rm -rf /var/lib/apt/lists/*

# Copy published app
COPY --from=publish /app/publish .

# Expose ports
EXPOSE 8080
EXPOSE 8081

ENTRYPOINT ["dotnet", "SEP490_G161_Fall2025_HRMS_FE.dll"]

