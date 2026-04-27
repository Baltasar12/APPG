import { apiClient } from '../api/axios';
import { User } from '../types/models';

export const authService = {
  login: async (credentials: any): Promise<{ user: User; token: string }> => {
    return apiClient.post('/auth/login', credentials);
  },
  
  register: async (payload: any): Promise<{ user: User; token: string }> => {
    return apiClient.post('/auth/register', payload);
  },
  
  getMe: async (): Promise<User> => {
    return apiClient.get('/users/me');
  }
};
