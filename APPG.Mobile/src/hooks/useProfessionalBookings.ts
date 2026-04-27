import { useState, useRef, useEffect } from 'react';
import { Alert } from 'react-native';
import { bookingService } from '../services/booking.service';
import { Booking } from '../types/models';
import { BookingStatus } from '../types/enums';

export const useProfessionalBookings = () => {
  const [bookings, setBookings] = useState<Booking[]>([]);
  const [loading, setLoading] = useState(false);
  const [refreshing, setRefreshing] = useState(false);
  const [actionLoadingId, setActionLoadingId] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const isMounted = useRef(true);

  useEffect(() => {
    fetchBookings();
    return () => {
      isMounted.current = false;
    };
  }, []);

  const fetchBookings = async (showLoading: boolean = true) => {
    try {
      if (!isMounted.current) return;
      if (showLoading) setLoading(true);
      const data = await bookingService.getBookings();
      
      // Sort by scheduled date descending
      data.sort((a, b) => new Date(b.scheduledDate).getTime() - new Date(a.scheduledDate).getTime());
      
      if (!isMounted.current) return;
      setBookings(data);
      setError(null);
    } catch (error: any) {
      if (!isMounted.current) return;
      setError(error?.message || 'Unexpected error');
      Alert.alert('Error', error?.message || 'Unexpected error');
    } finally {
      if (isMounted.current && showLoading) setLoading(false);
    }
  };

  const handleRefresh = async () => {
    if (!isMounted.current) return;
    setRefreshing(true);
    await fetchBookings(false);
    if (isMounted.current) setRefreshing(false);
  };

  const updateStatus = async (id: string, newStatus: BookingStatus) => {
    if (!isMounted.current || actionLoadingId === id) return;
    
    // Copy the array to prevent reference bugs (Safe Rollback)
    const prevBookings = [...bookings];
    
    try {
      setActionLoadingId(id);
      
      // Optimistic update
      setBookings(prev => 
        prev.map(b => 
          b.id === id ? { ...b, status: newStatus } : b
        )
      );

      for (let i = 0; i < 2; i++) {
        try {
          await bookingService.updateBookingStatus(id, newStatus);
          break;
        } catch (e) {
          if (i === 1) throw e;
        }
      }
      
    } catch (error: any) {
      console.error('Update booking failed:', error);

      // Revert optimistic update on failure using the safe copy
      setBookings(prevBookings);
      
      // Refetch to guarantee sync with truth
      await fetchBookings(false);
      
      if (isMounted.current) {
        Alert.alert('Error', error?.message || 'Unexpected error');
      }
    } finally {
      if (isMounted.current) {
        setActionLoadingId(null);
      }
    }
  };

  return {
    bookings,
    loading,
    refreshing,
    actionLoadingId,
    error,
    fetchBookings,
    handleRefresh,
    updateStatus,
  };
};
