# ?? Quick Start Guide

## Prerequisites
- .NET 8 SDK installed
- Node.js 18+ and npm installed

## Step 1: Start the Backend

```bash
cd C:\Users\Rehan\source\repos\LetsReg\LetsReg.Server
dotnet run
```

The API will be available at: **https://localhost:7082**

You should see:
- ? Database created automatically (weather.db)
- ? Initial weather sync starting
- ? Weather data for 159 cities being fetched
- ? Swagger UI available at https://localhost:7082/swagger

## Step 2: Start the Frontend

Open a new terminal:

```bash
cd C:\Users\Rehan\source\repos\LetsReg\letsreg.client
npm install  # Only needed first time
npm run dev
```

The app will be available at: **http://localhost:5173**

## Step 3: Use the Application

### View Weather Data
1. Open browser to http://localhost:5173
2. See the Weather Dashboard with data from 159 cities

### Search & Filter
- **Search**: Type city name (e.g., "London", "New York")
- **Temperature Filter**: Set min/max (e.g., 10°C to 25°C)
- Click **Search** button

### Sort Data
Click on column headers:
- **City** - Sort alphabetically
- **Temperature** - Sort by temperature
- **Humidity** - Sort by humidity
- **Last Updated** - Sort by update time

Click again to reverse order (? ?)

### View Details
- Click any row to see complete weather information
- Modal opens with all details
- Click outside or ? button to close

### Pagination
- Use **Previous/Next** buttons to navigate
- Change **page size** (10, 20, 50, 100 items)

## API Endpoints Available

Test via Swagger UI at https://localhost:7082/swagger:

### 1. Get All Weather (with filters)
```
GET /api/WeatherForecast
```
Try these examples:
- `?searchTerm=New` - Search cities with "New"
- `?sortBy=Temperature&sortOrder=desc` - Hottest cities first
- `?minTemperature=20` - Cities warmer than 20°C

### 2. Get Weather by ID
```
GET /api/WeatherForecast/1
```

### 3. Get Weather by City
```
GET /api/WeatherForecast/city/London
```

### 4. Get Cities List
```
GET /api/WeatherForecast/cities
```

### 5. Trigger Manual Sync
```
POST /api/WeatherForecast/sync
```

## Verify Everything Works

### Backend Checklist
- [ ] API starts without errors
- [ ] Database file created (weather.db)
- [ ] Initial sync completes
- [ ] Swagger UI opens
- [ ] Can call API endpoints

### Frontend Checklist
- [ ] App opens in browser
- [ ] Weather table displays data
- [ ] Search box works
- [ ] Sorting works (click headers)
- [ ] Pagination works
- [ ] Detail modal opens on row click

## Default Configuration

### Cities Tracked
159 major cities worldwide from:
- Asia (48 cities)
- Europe (35 cities)
- North America (40 cities)
- South America (8 cities)
- Africa (28 cities)
- Oceania (5 cities)

### Sync Interval
- **Every 10 minutes** automatically
- Can trigger manual sync via API

### API Key
OpenWeather API Key: `2957a0e9273ed110c9091da1a2048c42`

## Troubleshooting

### Backend Issues

**Port already in use:**
```bash
# Check Program.cs or launchSettings.json
# Change port if needed
```

**Database errors:**
```bash
# Delete weather.db and restart
# Database will be recreated
```

### Frontend Issues

**CORS errors:**
- Ensure backend is running on https://localhost:7082
- Check CORS configuration in Program.cs

**Connection refused:**
- Verify backend is running on port 7082
- Check `weatherService.ts` has correct API_BASE_URL

**Port conflict:**
```bash
# Vite will suggest alternate port
# Or specify: npm run dev -- --port 5174
```

**Module errors:**
```bash
# Clear and reinstall
rm -rf node_modules
npm install
```

## Next Steps

1. **Customize Cities**: Edit `appsettings.json` ? `OpenWeatherSettings.Cities`
2. **Change Sync Interval**: Edit `appsettings.json` ? `OpenWeatherSettings.UpdateIntervalMinutes`
3. **Modify UI**: Edit `letsreg.client/src/components/WeatherDashboard.tsx`
4. **Add Features**: See documentation for architecture details

## Example Usage

### Find Warmest Cities
1. Click **Temperature** column header twice (for descending)
2. See hottest cities at top

### Search for US Cities
1. Type "New" in search box
2. Press Enter or click Search
3. See New York, New Orleans, etc.

### Filter by Temperature Range
1. Min Temp: 15
2. Max Temp: 25
3. Click Search
4. See cities in comfortable temperature range

## Resources

- **API Documentation**: `LetsReg.Server/API_DOCUMENTATION.md`
- **Frontend Guide**: `letsreg.client/FRONTEND_DOCUMENTATION.md`
- **Cities List**: `LetsReg.Server/CITIES_LIST.md`
- **Complete Summary**: `IMPLEMENTATION_SUMMARY.md`

## Support

If you encounter issues:
1. Check console for errors (F12 in browser)
2. Check terminal output for backend errors
3. Review documentation files
4. Verify all prerequisites are installed

---

## ?? You're All Set!

Your weather application is now running with:
- ? 159 cities tracked
- ? Real-time weather data
- ? Interactive filtering and sorting
- ? Beautiful UI with animations
- ? Automatic background sync

Enjoy exploring global weather data! ??
