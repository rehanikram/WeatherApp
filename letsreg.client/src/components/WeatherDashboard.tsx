import { useState, useEffect } from 'react';
import { weatherService } from '../services/weatherService';
import type { WeatherListItem, WeatherQueryParams } from '../types/weather';
import './WeatherDashboard.css';

function WeatherDashboard() {
    const [weatherData, setWeatherData] = useState<WeatherListItem[]>([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [selectedWeather, setSelectedWeather] = useState<WeatherListItem | null>(null);
    
    // Filter and sort state
    const [searchTerm, setSearchTerm] = useState('');
    const [minTemp, setMinTemp] = useState<number | undefined>();
    const [maxTemp, setMaxTemp] = useState<number | undefined>();
    const [sortBy, setSortBy] = useState<'CityName' | 'Temperature' | 'LastUpdated' | 'Humidity'>('CityName');
    const [sortOrder, setSortOrder] = useState<'asc' | 'desc'>('asc');
    
    // Pagination state
    const [currentPage, setCurrentPage] = useState(1);
    const [pageSize, setPageSize] = useState(20);
    const [totalCount, setTotalCount] = useState(0);
    const [totalPages, setTotalPages] = useState(0);

    const fetchWeatherData = async () => {
        setLoading(true);
        setError(null);
        try {
            const params: WeatherQueryParams = {
                searchTerm: searchTerm || undefined,
                minTemperature: minTemp,
                maxTemperature: maxTemp,
                sortBy,
                sortOrder,
                pageNumber: currentPage,
                pageSize
            };
            
            const result = await weatherService.getWeatherList(params);
            setWeatherData(result.data);
            setTotalCount(result.totalCount);
            setTotalPages(result.totalPages);
        } catch (err) {
            setError(err instanceof Error ? err.message : 'Failed to fetch weather data');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchWeatherData();
    }, [currentPage, pageSize, sortBy, sortOrder]);

    const handleSearch = () => {
        setCurrentPage(1);
        fetchWeatherData();
    };

    const handleClearFilters = () => {
        setSearchTerm('');
        setMinTemp(undefined);
        setMaxTemp(undefined);
        setSortBy('CityName');
        setSortOrder('asc');
        setCurrentPage(1);
    };

    const handleSort = (column: 'CityName' | 'Temperature' | 'LastUpdated' | 'Humidity') => {
        if (sortBy === column) {
            setSortOrder(sortOrder === 'asc' ? 'desc' : 'asc');
        } else {
            setSortBy(column);
            setSortOrder('asc');
        }
        setCurrentPage(1);
    };

    const handleRowClick = (weather: WeatherListItem) => {
        setSelectedWeather(weather);
    };

    const closeModal = () => {
        setSelectedWeather(null);
    };

    const formatDate = (dateString: string) => {
        return new Date(dateString).toLocaleString();
    };

    const getSortIcon = (column: string) => {
        if (sortBy !== column) return '⇅';
        return sortOrder === 'asc' ? '↑' : '↓';
    };

    return (
        <div className="weather-dashboard">
            <h1>&#127758; Global Weather Dashboard</h1>
            
            {/* Filters Section */}
            <div className="filters-section">
                <div className="filter-row">
                    <input
                        type="text"
                        placeholder="Search city or weather condition..."
                        value={searchTerm}
                        onChange={(e) => setSearchTerm(e.target.value)}
                        onKeyPress={(e) => e.key === 'Enter' && handleSearch()}
                        className="search-input"
                    />
                    
                    <input
                        type="number"
                        placeholder="Min Temp (°C)"
                        value={minTemp ?? ''}
                        onChange={(e) => setMinTemp(e.target.value ? Number(e.target.value) : undefined)}
                        className="temp-input"
                    />
                    
                    <input
                        type="number"
                        placeholder="Max Temp (°C)"
                        value={maxTemp ?? ''}
                        onChange={(e) => setMaxTemp(e.target.value ? Number(e.target.value) : undefined)}
                        className="temp-input"
                    />
                    
                    <button onClick={handleSearch} className="btn btn-primary">
                        &#128269; Search
                    </button>
                    
                    <button onClick={handleClearFilters} className="btn btn-secondary">
                        &#10006; Clear
                    </button>
                </div>
                
                <div className="info-row">
                    <span>Total Results: {totalCount}</span>
                    <span>Page {currentPage} of {totalPages}</span>
                </div>
            </div>

            {/* Error Display */}
            {error && (
                <div className="error-message">
                    &#9888; {error}
                </div>
            )}

            {/* Loading State */}
            {loading && (
                <div className="loading">
                    <div className="spinner"></div>
                    Loading weather data...
                </div>
            )}

            {/* Weather Table */}
            {!loading && weatherData.length > 0 && (
                <div className="table-container">
                    <table className="weather-table">
                        <thead>
                            <tr>
                                <th onClick={() => handleSort('CityName')} className="sortable">
                                    City {getSortIcon('CityName')}
                                </th>
                                <th onClick={() => handleSort('Temperature')} className="sortable">
                                    Temperature {getSortIcon('Temperature')}
                                </th>
                                <th>Weather</th>
                                <th onClick={() => handleSort('Humidity')} className="sortable">
                                    Humidity {getSortIcon('Humidity')}
                                </th>
                                <th>Wind Speed</th>
                                <th onClick={() => handleSort('LastUpdated')} className="sortable">
                                    Last Updated {getSortIcon('LastUpdated')}
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            {weatherData.map((weather) => (
                                <tr 
                                    key={weather.id} 
                                    onClick={() => handleRowClick(weather)}
                                    className="clickable-row"
                                >
                                    <td className="city-name">{weather.cityName}</td>
                                    <td className="temperature">{weather.temperature.toFixed(1)}°C</td>
                                    <td className="weather-desc">{weather.weatherDescription}</td>
                                    <td>{weather.humidity}%</td>
                                    <td>{weather.windSpeed.toFixed(1)} m/s</td>
                                    <td className="date">{formatDate(weather.lastUpdated)}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            )}

            {/* No Results */}
            {!loading && weatherData.length === 0 && (
                <div className="no-results">
                    No weather data found. Try adjusting your filters.
                </div>
            )}

            {/* Pagination */}
            {!loading && totalPages > 1 && (
                <div className="pagination">
                    <button 
                        onClick={() => setCurrentPage(prev => Math.max(1, prev - 1))}
                        disabled={currentPage === 1}
                        className="btn btn-secondary"
                    >
                        ← Previous
                    </button>
                    
                    <span className="page-info">
                        Page {currentPage} of {totalPages}
                    </span>
                    
                    <select 
                        value={pageSize} 
                        onChange={(e) => {
                            setPageSize(Number(e.target.value));
                            setCurrentPage(1);
                        }}
                        className="page-size-select"
                    >
                        <option value={10}>10 per page</option>
                        <option value={20}>20 per page</option>
                        <option value={50}>50 per page</option>
                        <option value={100}>100 per page</option>
                    </select>
                    
                    <button 
                        onClick={() => setCurrentPage(prev => Math.min(totalPages, prev + 1))}
                        disabled={currentPage === totalPages}
                        className="btn btn-secondary"
                    >
                        Next →
                    </button>
                </div>
            )}

            {/* Detail Modal */}
            {selectedWeather && (
                <div className="modal-overlay" onClick={closeModal}>
                    <div className="modal-content" onClick={(e) => e.stopPropagation()}>
                        <button className="modal-close" onClick={closeModal}>&#10006;</button>
                        <h2>&#9925; {selectedWeather.cityName}</h2>
                        <div className="detail-grid">
                            <div className="detail-item">
                                <span className="detail-label">Temperature:</span>
                                <span className="detail-value">{selectedWeather.temperature.toFixed(1)}°C</span>
                            </div>
                            <div className="detail-item">
                                <span className="detail-label">Weather:</span>
                                <span className="detail-value">{selectedWeather.weatherDescription}</span>
                            </div>
                            <div className="detail-item">
                                <span className="detail-label">Humidity:</span>
                                <span className="detail-value">{selectedWeather.humidity}%</span>
                            </div>
                            <div className="detail-item">
                                <span className="detail-label">Wind Speed:</span>
                                <span className="detail-value">{selectedWeather.windSpeed.toFixed(1)} m/s</span>
                            </div>
                            <div className="detail-item">
                                <span className="detail-label">Last Updated:</span>
                                <span className="detail-value">{formatDate(selectedWeather.lastUpdated)}</span>
                            </div>
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
}

export default WeatherDashboard;
