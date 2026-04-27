import { apiClient } from '../api/axios';
import { Booking } from '../types/models';
import { BookingStatus } from '../types/enums';

export const bookingService = {
  getBookings: async (params?: any): Promise<Booking[]> => {
    return apiClient.get('/bookings', { params });
  },

  createBooking: async (payload: { professionalProfileId: string; description: string; scheduledDate: string }): Promise<Booking> => {
    return apiClient.post('/bookings', payload);
  },

  updateBookingStatus: async (id: string, status: BookingStatus): Promise<Booking> => {
    return apiClient.patch(`/bookings/${id}/status`, { status });
  }
};
