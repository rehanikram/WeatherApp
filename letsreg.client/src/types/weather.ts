export interface WeatherListItem {
    id: number;
    cityName: string;
    temperature: number;
    weatherDescription: string;
    humidity: number;
    windSpeed: number;
    lastUpdated: string;
}

export interface WeatherDetail {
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

export interface PagedResult<T> {
    data: T[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
    hasPreviousPage: boolean;
    hasNextPage: boolean;
}

export interface WeatherQueryParams {
    searchTerm?: string;
    minTemperature?: number;
    maxTemperature?: number;
    sortBy?: 'CityName' | 'Temperature' | 'LastUpdated' | 'Humidity';
    sortOrder?: 'asc' | 'desc';
    pageNumber?: number;
    pageSize?: number;
}
