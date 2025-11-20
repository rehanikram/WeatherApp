# OpenWeather API Integration

This project includes a complete implementation of an OpenWeather API integration service that fetches, persists, and syncs weather data for **159 major cities worldwide**.

## Features

- **Automatic Weather Data Sync**: Background service that automatically fetches weather data from OpenWeather API every 10 minutes
- **Global Coverage**: Tracks weather for 159 major cities across 6 continents
- **Database Persistence**: All weather data is stored in a SQLite database using Entity Framework Core
- **Repository Pattern**: Clean separation of data access logic using the repository pattern
- **RESTful API**: Exposes endpoints to retrieve weather data
- **Configurable Cities**: Easily configure which cities to track via `appsettings.json`
- **Automatic Cleanup**: Removes stale data when cities are removed from the configuration

## Architecture

The application follows clean architecture principles with clear separation of concerns:

### Layers

1. **Controllers** (`Controllers/`)
   - `WeatherForecastController` - REST API endpoints for weather data

2. **Services** (`Services/`)
   - `WeatherService` - Business logic for fetching and syncing weather data
   - `WeatherSyncBackgroundService` - Scheduled background service for automatic syncing
   - `OpenWeatherSettings` - Configuration model

3. **Repositories** (`Repositories/`)
   - `IWeatherRepository` - Repository interface defining data access operations
   - `WeatherRepository` - Implementation of repository pattern for weather data access

4. **Data** (`Data/`)
   - `WeatherDbContext` - Entity Framework Core database context

5. **Models** (`Models/`)
   - `WeatherData` - Database entity for weather information
   - `OpenWeatherResponse` - DTOs for OpenWeather API responses

### Repository Pattern

The repository pattern abstracts database operations, providing:
- **Testability**: Easy to mock for unit testing
- **Maintainability**: Database logic centralized in one place
- **Flexibility**: Can switch databases without changing service logic

Repository methods:
- `GetAllAsync()` - Retrieve all weather records
- `GetByCityNameAsync(cityName)` - Get weather by city name
- `GetByApiIdAsync(apiId)` - Get weather by OpenWeather API ID
- `AddAsync(weatherData)` - Add new weather record
- `UpdateAsync(weatherData)` - Update existing weather record
- `RemoveByCityNamesAsync(cityNames)` - Remove records not in city list
- `SaveChangesAsync()` - Persist changes to database

## Cities Coverage

The service tracks **159 major cities** worldwide:

- **Asia**: 48 cities (Tokyo, Delhi, Shanghai, Mumbai, Beijing, Seoul, Singapore, Dubai, etc.)
- **Europe**: 35 cities (London, Paris, Berlin, Rome, Moscow, Madrid, Amsterdam, etc.)
- **North America**: 40 cities (New York, Los Angeles, Toronto, Chicago, Miami, etc.)
- **South America**: 8 cities (Sao Paulo, Rio de Janeiro, Buenos Aires, Lima, etc.)
- **Africa**: 28 cities (Cairo, Lagos, Johannesburg, Nairobi, Cape Town, etc.)
- **Oceania**: 5 cities (Sydney, Melbourne, Auckland, etc.)

?? See [CITIES_LIST.md](CITIES_LIST.md) for the complete list organized by region.

## Configuration

The weather service is configured in `appsettings.json`:

```json
"OpenWeatherSettings": {
  "ApiKey": "2957a0e9273ed110c9091da1a2048c42",
  "BaseUrl": "https://api.openweathermap.org/data/2.5",
  "Cities": [
    "Tokyo",
    "Delhi",
    "Shanghai",
    ...
    // 159 cities total
  ],
  "UpdateIntervalMinutes": 10
}
```

You can modify:
- `Cities`: Add or remove cities to track
- `UpdateIntervalMinutes`: Change how often the service syncs with OpenWeather API
- `ApiKey`: Use your own OpenWeather API key if needed

## API Endpoints

### Get All Weather Data
```
GET /WeatherForecast
```
Returns weather data for all configured cities (159 cities).

### Get Weather by City
```
GET /WeatherForecast/city/{cityName}
```
Returns weather data for a specific city.

Example: `GET /WeatherForecast/city/London`

### Manual Sync Trigger
```
POST /WeatherForecast/sync
```
Manually triggers a weather data sync for all cities.

## Database

The application uses SQLite with a file named `weather.db` in the application directory. The database is automatically created on application startup.

### Weather Data Model

Each weather record includes:
- City name and coordinates
- Temperature (current, feels like, min, max)
- Pressure and humidity
- Weather conditions (main, description)
- Wind speed and direction
- Cloudiness
- Timestamps

## Dependency Injection

The application uses ASP.NET Core's built-in dependency injection:

```csharp
// Database Context
builder.Services.AddDbContext<WeatherDbContext>()

// Repository Layer
builder.Services.AddScoped<IWeatherRepository, WeatherRepository>()

// Service Layer
builder.Services.AddScoped<IWeatherService, WeatherService>()

// Background Service
builder.Services.AddHostedService<WeatherSyncBackgroundService>()
```

## Background Service

The `WeatherSyncBackgroundService` runs automatically when the application starts:
1. Performs an initial sync on startup (159 API calls)
2. Continues syncing at the configured interval (every 10 minutes)
3. Updates existing records and adds new ones
4. Removes records for cities no longer in the configuration

### API Rate Limits

With **159 cities** and **10-minute intervals**:
- **159 API calls** every 10 minutes
- **~954 calls per hour**
- **~22,896 calls per day**

This is well within the OpenWeather free tier limit of **1,000,000 calls/month**.

?? **Note**: OpenWeather has a **60 calls/minute** rate limit. The service processes cities sequentially, so 159 cities take approximately **2-3 minutes** per sync cycle.

## OpenWeather API

This implementation uses the OpenWeather Current Weather Data API (free tier):
- **Endpoint**: `https://api.openweathermap.org/data/2.5/weather?q={city}&appid={key}&units=metric`
- **Method**: City name query parameter (`q`)
- **Units**: Metric (Celsius for temperature)
- **Documentation**: https://openweathermap.org/current

### Why City Name (not lat/lon)?

We use the city name approach because:
- ? Simpler configuration (no need to manage coordinates)
- ? More readable and maintainable
- ? OpenWeather API handles city name resolution automatically
- ? Supports most major cities worldwide

## Testing

You can test the implementation using:
1. Swagger UI (available at `/swagger` in development mode)
2. Any HTTP client (Postman, curl, etc.)

Example curl commands:
```bash
# Get all weather data
curl https://localhost:7xxx/WeatherForecast

# Get weather for specific city
curl https://localhost:7xxx/WeatherForecast/city/London

# Trigger manual sync
curl -X POST https://localhost:7xxx/WeatherForecast/sync
```

## Benefits of Current Architecture

1. **Separation of Concerns**: Controllers, services, and repositories have distinct responsibilities
2. **Testability**: Repository can be mocked for unit testing services
3. **Maintainability**: Easy to modify database operations without touching business logic
4. **Scalability**: Can add caching, different data sources, or switch databases easily
5. **Clean Code**: Each class has a single responsibility
6. **Global Coverage**: Comprehensive weather data for major cities worldwide
