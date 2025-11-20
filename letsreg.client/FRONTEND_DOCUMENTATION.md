# Weather Dashboard - Frontend Documentation

## Overview
A React + TypeScript application that displays global weather data from 159 major cities worldwide with filtering, sorting, and pagination capabilities.

## Features

### ?? **Global Weather Data**
- Displays weather for 159 major cities
- Real-time data synced every 10 minutes
- Temperature in Celsius
- Weather conditions, humidity, wind speed

### ?? **Search & Filter**
- **Search:** Search by city name or weather condition
- **Temperature Filter:** Set minimum and maximum temperature ranges
- **Real-time filtering:** Results update as you type

### ?? **Sorting**
Click on column headers to sort by:
- **City Name** (A-Z or Z-A)
- **Temperature** (Low to High or High to Low)
- **Humidity** (%)
- **Last Updated** (Recent first or oldest first)

### ?? **Pagination**
- Configurable page size (10, 20, 50, 100 items per page)
- Easy navigation between pages
- Shows total results and current page

### ?? **Responsive Design**
- Mobile-friendly interface
- Adaptive layout for all screen sizes
- Touch-friendly controls

### ?? **Detail View**
Click on any row to see detailed weather information in a modal:
- Temperature details
- Weather conditions
- Humidity and wind information
- Last update time

## Technology Stack

### Frontend
- **React 19** - UI framework
- **TypeScript** - Type-safe development
- **Vite** - Build tool and dev server
- **CSS3** - Custom styling with animations

### Backend
- **.NET 8** - Backend framework
- **AutoMapper** - DTO mapping
- **Entity Framework Core** - Data access
- **SQLite** - Database

## Project Structure

```
letsreg.client/
??? src/
?   ??? components/
?   ?   ??? WeatherDashboard.tsx    # Main dashboard component
?   ?   ??? WeatherDashboard.css    # Dashboard styles
?   ??? services/
?   ?   ??? weatherService.ts       # API service
?   ??? types/
?   ?   ??? weather.ts              # TypeScript interfaces
?   ??? App.tsx                     # App entry component
?   ??? App.css                     # App styles
?   ??? main.tsx                    # Entry point
??? package.json
??? vite.config.ts
```

## API Integration

### Base URL
```typescript
const API_BASE_URL = 'https://localhost:7138/api/WeatherForecast';
```

### Service Methods

```typescript
// Get paginated weather list with filters
weatherService.getWeatherList(params: WeatherQueryParams)

// Get detailed weather by ID
weatherService.getWeatherDetail(id: number)

// Get weather by city name
weatherService.getWeatherByCity(cityName: string)

// Get all cities
weatherService.getCities()

// Trigger manual sync
weatherService.triggerSync()
```

## TypeScript Interfaces

### WeatherListItem
```typescript
interface WeatherListItem {
    id: number;
    cityName: string;
    temperature: number;
    weatherDescription: string;
    humidity: number;
    windSpeed: number;
    lastUpdated: string;
}
```

### WeatherDetail
```typescript
interface WeatherDetail {
    id: number;
    cityName: string;
    latitude: number;
    longitude: number;
    temperature: number;
    feelsLike: number;
    tempMin: number;
    tempMax: number;
    pressure: number;
    humidity: number;
    weatherMain: string;
    weatherDescription: string;
    windSpeed: number;
    windDeg: number;
    cloudiness: number;
    dateTime: string;
    lastUpdated: string;
    apiId: string;
}
```

### PagedResult
```typescript
interface PagedResult<T> {
    data: T[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
    hasPreviousPage: boolean;
    hasNextPage: boolean;
}
```

## Component Features

### WeatherDashboard Component

**State Management:**
- Weather data list
- Loading states
- Error handling
- Filter parameters (search, temperature range)
- Sort parameters (column, order)
- Pagination (page number, page size)
- Selected weather detail

**User Interactions:**
1. **Search:** Type in search box and press Enter or click Search button
2. **Filter:** Set min/max temperature and click Search
3. **Sort:** Click column headers to toggle sort order
4. **Paginate:** Use Previous/Next buttons or change page size
5. **View Details:** Click any row to open detail modal
6. **Clear Filters:** Reset all filters and sorting

## Styling

### Design System
- **Primary Color:** Blue gradient (#3498db, #2980b9)
- **Header Gradient:** Purple gradient (#667eea to #764ba2)
- **Success Color:** Green (#27ae60)
- **Error Color:** Red (#e74c3c)
- **Neutral Colors:** Grays (#ecf0f1, #95a5a6, #7f8c8d)

### Animations
- Fade-in for modal overlay
- Slide-up for modal content
- Hover effects on buttons and table rows
- Loading spinner animation

### Responsive Breakpoints
- Mobile: < 768px
- Tablet: 768px - 1024px
- Desktop: > 1024px

## Installation & Setup

### Prerequisites
- Node.js 18+ and npm
- .NET 8 SDK

### Install Dependencies
```bash
cd letsreg.client
npm install
```

### Run Development Server
```bash
npm run dev
```

The app will be available at `http://localhost:5173`

### Build for Production
```bash
npm run build
```

## Usage Examples

### Basic Search
```typescript
// Search for cities containing "New"
searchTerm = "New"
```

### Temperature Filtering
```typescript
// Find cities with temperature between 10°C and 25°C
minTemp = 10
maxTemp = 25
```

### Sorting
```typescript
// Sort by temperature, highest first
sortBy = "Temperature"
sortOrder = "desc"
```

### Pagination
```typescript
// Show 50 items per page
pageSize = 50
pageNumber = 1
```

## Error Handling

The dashboard handles:
- **Network errors:** Displays error message
- **API errors:** Shows user-friendly error
- **Loading states:** Shows spinner during data fetch
- **Empty results:** Displays "No results" message

## Performance Considerations

- **Pagination:** Only loads requested page data
- **Debouncing:** Can be added to search input
- **Memoization:** Consider using React.memo for row components
- **Virtual scrolling:** Can be implemented for very large datasets

## Future Enhancements

Possible improvements:
- [ ] Add weather icons
- [ ] Display temperature trends/charts
- [ ] Add favorites/bookmarks
- [ ] Export data to CSV/Excel
- [ ] Add dark mode
- [ ] Implement real-time updates with SignalR
- [ ] Add weather maps
- [ ] Include weather forecasts
- [ ] Add unit conversion (°C/°F)
- [ ] Implement offline mode with service workers

## Browser Support

- Chrome/Edge (latest 2 versions)
- Firefox (latest 2 versions)
- Safari (latest 2 versions)
- Mobile browsers (iOS Safari, Chrome Mobile)

## Accessibility

- Semantic HTML elements
- Keyboard navigation support
- ARIA labels for interactive elements
- Screen reader friendly
- High contrast mode support

## Troubleshooting

### CORS Issues
If you see CORS errors:
1. Check backend is running on `https://localhost:7138`
2. Verify CORS configuration in `Program.cs`
3. Update `API_BASE_URL` if backend port changed

### Data Not Loading
1. Ensure backend is running
2. Check browser console for errors
3. Verify API endpoints in Network tab
4. Check database has data (trigger manual sync)

### Build Errors
```bash
# Clear node_modules and reinstall
rm -rf node_modules
npm install

# Clear Vite cache
rm -rf node_modules/.vite
```
