import React from 'react';
import { View, Text, FlatList, StyleSheet, ActivityIndicator, TouchableOpacity, RefreshControl } from 'react-native';
import { useAuthStore } from '../../store/auth.store';
import { Booking } from '../../types/models';
import { BookingStatus } from '../../types/enums';
import { useProfessionalBookings } from '../../hooks/useProfessionalBookings';

const STATUS_COLORS = {
  PENDING: '#f0ad4e',
  ACCEPTED: '#5cb85c',
  REJECTED: '#d9534f',
  CANCELLED: '#d9534f',
  COMPLETED: '#0275d8',
};

export default function ProfessionalBookingsScreen() {
  const logout = useAuthStore((state) => state.logout);
  const {
    bookings,
    loading,
    refreshing,
    actionLoadingId,
    error,
    handleRefresh,
    updateStatus,
  } = useProfessionalBookings();

  const handleLogout = async () => {
    await logout();
  };

  const renderItem = ({ item }: { item: Booking }) => (
    <View style={styles.card}>
      <View style={styles.cardHeader}>
        <Text style={styles.date}>
          {new Date(item.scheduledDate).toLocaleString('es-AR')}
        </Text>
        <View style={[styles.statusBadge, { backgroundColor: STATUS_COLORS[item.status as keyof typeof STATUS_COLORS] || '#666' }]}>
          <Text style={styles.statusText}>{item.status}</Text>
        </View>
      </View>
      
      <Text style={styles.desc}>{item.description}</Text>
      
      <View style={styles.actionsContainer}>
        {item.status === BookingStatus.PENDING && (
          <>
            <TouchableOpacity 
              style={[styles.actionButton, styles.acceptButton, actionLoadingId === item.id && { opacity: 0.5 }]} 
              onPress={() => updateStatus(item.id, BookingStatus.ACCEPTED)}
              disabled={actionLoadingId === item.id}
            >
              <Text style={styles.actionButtonText}>{actionLoadingId === item.id ? '...' : 'Accept'}</Text>
            </TouchableOpacity>
            <TouchableOpacity 
              style={[styles.actionButton, styles.rejectButton, actionLoadingId === item.id && { opacity: 0.5 }]} 
              onPress={() => updateStatus(item.id, BookingStatus.REJECTED)}
              disabled={actionLoadingId === item.id}
            >
              <Text style={styles.actionButtonText}>{actionLoadingId === item.id ? '...' : 'Reject'}</Text>
            </TouchableOpacity>
          </>
        )}
        
        {item.status === BookingStatus.ACCEPTED && (
          <TouchableOpacity 
            style={[styles.actionButton, styles.completeButton, actionLoadingId === item.id && { opacity: 0.5 }]} 
            onPress={() => updateStatus(item.id, BookingStatus.COMPLETED)}
            disabled={actionLoadingId === item.id}
          >
            <Text style={styles.actionButtonText}>{actionLoadingId === item.id ? '...' : 'Mark as Completed'}</Text>
          </TouchableOpacity>
        )}
      </View>
    </View>
  );

  return (
    <View style={styles.container}>
      <View style={styles.header}>
        <Text style={styles.title}>My Bookings</Text>
        <TouchableOpacity onPress={handleLogout}>
          <Text style={styles.logoutText}>Logout</Text>
        </TouchableOpacity>
      </View>

      {loading && bookings.length === 0 ? (
        <ActivityIndicator size="large" color="#0056b3" style={styles.loader} />
      ) : error ? (
        <Text style={styles.error}>{error}</Text>
      ) : !bookings.length ? (
        <Text style={styles.empty}>No bookings yet</Text>
      ) : (
        <FlatList
          data={bookings}
          keyExtractor={(item) => item.id}
          renderItem={renderItem}
          contentContainerStyle={styles.list}
          refreshControl={
            <RefreshControl
              refreshing={refreshing}
              onRefresh={handleRefresh}
            />
          }
        />
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#f5f5f5',
    paddingTop: 50,
  },
  header: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    paddingHorizontal: 20,
    marginBottom: 10
  },
  title: {
    fontSize: 24,
    fontWeight: 'bold',
    color: '#333'
  },
  logoutText: {
    color: '#0056b3',
    fontSize: 16
  },
  loader: {
    marginTop: 50
  },
  error: {
    color: 'red',
    textAlign: 'center',
    marginTop: 20,
    paddingHorizontal: 20
  },
  empty: {
    textAlign: 'center',
    marginTop: 20,
    color: '#666'
  },
  list: {
    padding: 10
  },
  card: {
    backgroundColor: '#fff',
    padding: 15,
    borderRadius: 8,
    marginBottom: 15,
    shadowColor: '#000',
    shadowOpacity: 0.1,
    shadowOffset: { width: 0, height: 2 },
    shadowRadius: 4,
    elevation: 3
  },
  cardHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 10
  },
  date: {
    fontSize: 14,
    fontWeight: '600',
    color: '#333'
  },
  statusBadge: {
    paddingHorizontal: 8,
    paddingVertical: 4,
    borderRadius: 12,
  },
  statusText: {
    color: '#fff',
    fontSize: 12,
    fontWeight: 'bold'
  },
  desc: {
    fontSize: 16,
    color: '#555',
    marginBottom: 15,
    lineHeight: 22
  },
  actionsContainer: {
    flexDirection: 'row',
    justifyContent: 'flex-end',
    gap: 10
  },
  actionButton: {
    paddingHorizontal: 15,
    paddingVertical: 8,
    borderRadius: 6,
    minWidth: 80,
    alignItems: 'center'
  },
  acceptButton: {
    backgroundColor: '#5cb85c'
  },
  rejectButton: {
    backgroundColor: '#d9534f'
  },
  completeButton: {
    backgroundColor: '#0275d8'
  },
  actionButtonText: {
    color: '#fff',
    fontWeight: 'bold'
  }
});
