import { Role, BookingStatus } from './enums';

export interface User {
  id: string;
  email: string;
  firstName?: string;
  lastName?: string;
  role: Role;
  createdAt: string;
  updatedAt: string;
}

export interface ProfessionalCategory {
  id: string;
  name: string;
}

export interface ReviewShort {
  id: string;
  rating: number;
  comment: string;
}

export interface ProfessionalProfile {
  id: string;
  userId: string;
  fullName: string;
  description: string;
  rating: number;
  hourlyPrice: number;
  categories?: ProfessionalCategory[];
  recentReviews?: ReviewShort[];
  createdAt: string;
  updatedAt: string;
}

export interface Booking {
  id: string;
  professionalId: string;
  clientId: string;
  description?: string;
  status: BookingStatus;
  scheduledDate: string;
  updatedAt: string;
  hasReview?: boolean;
}

export interface Review {
  id: string;
  bookingId: string;
  clientId: string;
  professionalId: string;
  rating: number;
  comment: string;
  createdAt: string;
  updatedAt: string;
}

export interface PaginationMeta {
  total: number;
  page: number;
  limit: number;
}

export interface ApiResponse<T> {
  data: T;
  meta?: PaginationMeta;
}
