import React, { useEffect, useState } from 'react';
import { View, Text, FlatList, StyleSheet, ActivityIndicator, TouchableOpacity, Modal, TextInput, Alert } from 'react-native';
import { bookingService } from '../../services/booking.service';
import { reviewService } from '../../services/review.service';
import { Booking } from '../../types/models';
import { BookingStatus } from '../../types/enums';

export default function ClientBookingsScreen() {
  const [bookings, setBookings] = useState<Booking[]>([]);
  const [loading, setLoading] = useState(true);
  const [refreshing, setRefreshing] = useState(false);

  // Review Modal State
  const [reviewModalVisible, setReviewModalVisible] = useState(false);
  const [selectedBooking, setSelectedBooking] = useState<Booking | null>(null);
  const [rating, setRating] = useState<number>(5);
  const [comment, setComment] = useState('');
  const [submittingReview, setSubmittingReview] = useState(false);

  const fetchBookings = async () => {
    try {
      const data = await bookingService.getBookings();
      setBookings(data);
    } catch (err: any) {
      Alert.alert('Error', err.message || 'Could not fetch bookings');
    } finally {
      setLoading(false);
      setRefreshing(false);
    }
  };

  useEffect(() => {
    fetchBookings();
  }, []);

  const onRefresh = () => {
    setRefreshing(true);
    fetchBookings();
  };

  const openReviewModal = (booking: Booking) => {
    setSelectedBooking(booking);
    setRating(5);
    setComment('');
    setReviewModalVisible(true);
  };

  const closeReviewModal = () => {
    setReviewModalVisible(false);
    setSelectedBooking(null);
  };

  const submitReview = async () => {
    if (!selectedBooking) return;
    if (rating < 1 || rating > 5) {
      Alert.alert('Validation Error', 'Rating must be between 1 and 5');
      return;
    }

    try {
      setSubmittingReview(true);
      await reviewService.createReview({
        bookingId: selectedBooking.id,
        rating,
        comment
      });
      Alert.alert('Success', 'Review submitted successfully!');
      closeReviewModal();
      // Refetch bookings to update hasReview flag
      fetchBookings();
    } catch (err: any) {
      Alert.alert('Error', err.message || 'Could not submit review');
    } finally {
      setSubmittingReview(false);
    }
  };

  const renderItem = ({ item }: { item: Booking }) => (
    <View style={styles.card}>
      <Text style={styles.title}>Professional ID: {item.professionalId.substring(0, 8)}...</Text>
      <Text style={styles.desc}>{item.description}</Text>
      <Text style={styles.date}>Date: {new Date(item.scheduledDate).toLocaleString()}</Text>
      
      <View style={styles.footer}>
        <View style={[styles.badge, { backgroundColor: getStatusColor(item.status) }]}>
          <Text style={styles.badgeText}>{item.status}</Text>
        </View>

        {item.status === BookingStatus.COMPLETED && !item.hasReview && (
          <TouchableOpacity 
            style={styles.reviewButton} 
            onPress={() => openReviewModal(item)}
          >
            <Text style={styles.reviewButtonText}>Leave Review</Text>
          </TouchableOpacity>
        )}
        {item.status === BookingStatus.COMPLETED && item.hasReview && (
          <Text style={styles.reviewedText}>✓ Reviewed</Text>
        )}
      </View>
    </View>
  );

  return (
    <View style={styles.container}>
      <Text style={styles.headerTitle}>My Bookings</Text>

      {loading ? (
        <ActivityIndicator size="large" color="#0056b3" style={styles.loader} />
      ) : bookings.length === 0 ? (
        <Text style={styles.empty}>No bookings found.</Text>
      ) : (
        <FlatList
          data={bookings}
          keyExtractor={(item) => item.id}
          renderItem={renderItem}
          contentContainerStyle={styles.list}
          refreshing={refreshing}
          onRefresh={onRefresh}
        />
      )}

      {/* Review Modal */}
      <Modal
        visible={reviewModalVisible}
        animationType="slide"
        transparent={true}
        onRequestClose={closeReviewModal}
      >
        <View style={styles.modalOverlay}>
          <View style={styles.modalContent}>
            <Text style={styles.modalTitle}>Leave a Review</Text>
            
            <Text style={styles.label}>Rating (1-5)</Text>
            <View style={styles.ratingContainer}>
              {[1, 2, 3, 4, 5].map((star) => (
                <TouchableOpacity key={star} onPress={() => setRating(star)}>
                  <Text style={[styles.star, rating >= star ? styles.starSelected : styles.starUnselected]}>
                    ★
                  </Text>
                </TouchableOpacity>
              ))}
            </View>

            <Text style={styles.label}>Comment</Text>
            <TextInput
              style={styles.textInput}
              value={comment}
              onChangeText={setComment}
              placeholder="How was the service?"
              multiline
            />

            <View style={styles.modalActions}>
              <TouchableOpacity style={styles.cancelButton} onPress={closeReviewModal} disabled={submittingReview}>
                <Text style={styles.cancelButtonText}>Cancel</Text>
              </TouchableOpacity>
              <TouchableOpacity style={styles.submitButton} onPress={submitReview} disabled={submittingReview}>
                {submittingReview ? (
                  <ActivityIndicator color="#fff" size="small" />
                ) : (
                  <Text style={styles.submitButtonText}>Submit</Text>
                )}
              </TouchableOpacity>
            </View>
          </View>
        </View>
      </Modal>
    </View>
  );
}

const getStatusColor = (status: BookingStatus) => {
  switch (status) {
    case BookingStatus.PENDING: return '#ffa500';
    case BookingStatus.ACCEPTED: return '#0056b3';
    case BookingStatus.COMPLETED: return '#28a745';
    case BookingStatus.REJECTED:
    case BookingStatus.CANCELLED: return '#dc3545';
    default: return '#6c757d';
  }
};

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#f5f5f5', paddingTop: 50 },
  headerTitle: { fontSize: 24, fontWeight: 'bold', color: '#333', paddingHorizontal: 20, marginBottom: 10 },
  loader: { marginTop: 50 },
  empty: { textAlign: 'center', marginTop: 20, color: '#666' },
  list: { padding: 10 },
  card: { backgroundColor: '#fff', padding: 15, borderRadius: 8, marginBottom: 10, shadowColor: '#000', shadowOpacity: 0.1, shadowOffset: { width: 0, height: 2 }, shadowRadius: 4, elevation: 3 },
  title: { fontSize: 16, fontWeight: '600', marginBottom: 5 },
  desc: { color: '#666', marginBottom: 5 },
  date: { color: '#888', marginBottom: 10, fontSize: 12 },
  footer: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center' },
  badge: { paddingHorizontal: 10, paddingVertical: 4, borderRadius: 12 },
  badgeText: { color: '#fff', fontSize: 12, fontWeight: 'bold' },
  reviewButton: { backgroundColor: '#ffc107', paddingHorizontal: 15, paddingVertical: 6, borderRadius: 20 },
  reviewButtonText: { color: '#333', fontWeight: 'bold', fontSize: 12 },
  reviewedText: { color: '#28a745', fontWeight: 'bold', fontSize: 12 },
  
  // Modal styles
  modalOverlay: { flex: 1, backgroundColor: 'rgba(0,0,0,0.5)', justifyContent: 'center', padding: 20 },
  modalContent: { backgroundColor: '#fff', borderRadius: 12, padding: 20 },
  modalTitle: { fontSize: 20, fontWeight: 'bold', marginBottom: 20, textAlign: 'center' },
  label: { fontSize: 14, fontWeight: 'bold', marginBottom: 8, color: '#333' },
  ratingContainer: { flexDirection: 'row', justifyContent: 'center', marginBottom: 20 },
  star: { fontSize: 40, marginHorizontal: 5 },
  starSelected: { color: '#ffc107' },
  starUnselected: { color: '#e0e0e0' },
  textInput: { borderWidth: 1, borderColor: '#ddd', borderRadius: 8, padding: 12, minHeight: 100, textAlignVertical: 'top', marginBottom: 20 },
  modalActions: { flexDirection: 'row', justifyContent: 'flex-end', gap: 10 },
  cancelButton: { paddingHorizontal: 20, paddingVertical: 10, borderRadius: 8, backgroundColor: '#f8f9fa' },
  cancelButtonText: { color: '#333', fontWeight: 'bold' },
  submitButton: { paddingHorizontal: 20, paddingVertical: 10, borderRadius: 8, backgroundColor: '#0056b3', minWidth: 80, alignItems: 'center' },
  submitButtonText: { color: '#fff', fontWeight: 'bold' }
});
