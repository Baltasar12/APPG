import { apiClient } from '../api/axios';
import { Review } from '../types/models';

export const reviewService = {
  createReview: async (payload: { bookingId: string; rating: number; comment?: string }): Promise<Review> => {
    return apiClient.post('/reviews', payload);
  }
};
