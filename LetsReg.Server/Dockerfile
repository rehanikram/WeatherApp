# Stage 1: Build the .NET application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["LetsReg.Server/LetsReg.Server.csproj", "LetsReg.Server/"]
RUN dotnet restore "LetsReg.Server/LetsReg.Server.csproj"

# Copy the rest of the application code
COPY LetsReg.Server/ LetsReg.Server/
WORKDIR "/src/LetsReg.Server"

# Build the application
RUN dotnet build "LetsReg.Server.csproj" -c Release -o /app/build

# Stage 2: Publish the application
FROM build AS publish
RUN dotnet publish "LetsReg.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Create the runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install curl for healthcheck
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published application
COPY --from=publish /app/publish .

# Create directory for database
RUN mkdir -p /app/data

# Expose ports
EXPOSE 8080
EXPOSE 8081

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=30s --retries=3 \
  CMD curl -f http://localhost:8080/api/WeatherForecast || exit 1

# Run the application
ENTRYPOINT ["dotnet", "LetsReg.Server.dll"]
