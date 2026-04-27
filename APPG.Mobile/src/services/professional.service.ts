import { apiClient } from '../api/axios';
import { ProfessionalProfile } from '../types/models';

export const professionalService = {
  getProfessionals: async (params?: any): Promise<ProfessionalProfile[]> => {
    return apiClient.get('/professionals', { params });
  },

  getProfessionalById: async (id: string): Promise<ProfessionalProfile> => {
    return apiClient.get(`/professionals/${id}`);
  }
};
