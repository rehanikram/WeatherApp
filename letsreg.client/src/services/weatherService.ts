import type { WeatherListItem, WeatherDetail, PagedResult, WeatherQueryParams } from '../types/weather';
import { authService } from './authService';

const API_BASE_URL = import.meta.env.VITE_API_URL || '/api/WeatherForecast';

export const weatherService = {
    async getWeatherList(params: WeatherQueryParams): Promise<PagedResult<WeatherListItem>> {
        const queryParams = new URLSearchParams();
        
        if (params.searchTerm) queryParams.append('searchTerm', params.searchTerm);
        if (params.minTemperature !== undefined) queryParams.append('minTemperature', params.minTemperature.toString());
        if (params.maxTemperature !== undefined) queryParams.append('maxTemperature', params.maxTemperature.toString());
        if (params.sortBy) queryParams.append('sortBy', params.sortBy);
        if (params.sortOrder) queryParams.append('sortOrder', params.sortOrder);
        if (params.pageNumber) queryParams.append('pageNumber', params.pageNumber.toString());
        if (params.pageSize) queryParams.append('pageSize', params.pageSize.toString());

        const response = await fetch(`${API_BASE_URL}?${queryParams.toString()}`);
        if (!response.ok) throw new Error('Failed to fetch weather data');
        return response.json();
    },

    async getWeatherDetail(id: number): Promise<WeatherDetail> {
        const response = await fetch(`${API_BASE_URL}/${id}`);
        if (!response.ok) throw new Error('Failed to fetch weather detail');
        return response.json();
    },

    async getWeatherByCity(cityName: string): Promise<WeatherDetail> {
        const response = await fetch(`${API_BASE_URL}/city/${cityName}`);
        if (!response.ok) throw new Error('Failed to fetch weather for city');
        return response.json();
    },

    async getCities(): Promise<{ id: number; cityName: string }[]> {
        const response = await fetch(`${API_BASE_URL}/cities`);
        if (!response.ok) throw new Error('Failed to fetch cities');
        return response.json();
    },

    async triggerSync(): Promise<{ message: string }> {
        const token = authService.getToken();
        if (!token) {
            throw new Error('Authentication required');
        }

        const response = await fetch(`${API_BASE_URL}/sync`, {
            method: 'POST',
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        if (!response.ok) {
            if (response.status === 401) {
                throw new Error('Authentication required');
            }
            if (response.status === 403) {
                throw new Error('Admin privileges required');
            }
            throw new Error('Failed to trigger sync');
        }
        return response.json();
    }
};