import axios, { AxiosInstance, AxiosResponse, InternalAxiosRequestConfig } from 'axios';
import * as SecureStore from 'expo-secure-store';
import { useAuthStore } from '../store/auth.store';

console.log("API URL:", process.env.EXPO_PUBLIC_API_URL);

export const apiClient: AxiosInstance = axios.create({
  baseURL: process.env.EXPO_PUBLIC_API_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Request Interceptor
apiClient.interceptors.request.use(
  async (config: InternalAxiosRequestConfig) => {
    const token = await SecureStore.getItemAsync('token');
    if (token && config.headers) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Response Interceptor
apiClient.interceptors.response.use(
  (response: AxiosResponse) => {
    // Unpack data.data as requested by API Contract
    return response.data.data;
  },
  async (error) => {
    if (error.response?.status === 401) {
      // Clear token and reset store
      await SecureStore.deleteItemAsync('token');
      useAuthStore.getState().logout();
    }
    
    // Process known error format
    const errorData = error.response?.data;
    if (errorData && errorData.message) {
      return Promise.reject(new Error(errorData.message));
    }
    
    return Promise.reject(error);
  }
);
