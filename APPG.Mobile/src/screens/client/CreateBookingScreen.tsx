import React, { useState } from 'react';
import { View, Text, TextInput, TouchableOpacity, StyleSheet, ActivityIndicator, Alert, Platform } from 'react-native';
import { useRoute, useNavigation, RouteProp } from '@react-navigation/native';
import { NativeStackNavigationProp } from '@react-navigation/native-stack';
import DateTimePicker from '@react-native-community/datetimepicker';
import { RootStackParamList } from '../../navigation';
import { bookingService } from '../../services/booking.service';

type CreateBookingScreenRouteProp = RouteProp<RootStackParamList, 'CreateBooking'>;

type NavigationProp = NativeStackNavigationProp<RootStackParamList, 'CreateBooking'>;

export default function CreateBookingScreen() {
  const route = useRoute<CreateBookingScreenRouteProp>();
  const navigation = useNavigation<NavigationProp>();

  const { professionalId, professionalName } = route.params;
  console.log('ROUTE PARAM ID:', professionalId);

  const [description, setDescription] = useState('');
  const [date, setDate] = useState(new Date(Date.now() + 86400000));
  const [showPicker, setShowPicker] = useState(false);
  const [loading, setLoading] = useState(false);
  const [mode, setMode] = useState<'date' | 'time'>('date');
  const [professional, setProfessional] = useState<any>(null);
  const [loadingProf, setLoadingProf] = useState(true);

  React.useEffect(() => {
    const fetchProf = async () => {
      try {
        const data = await require('../../services/professional.service').professionalService.getProfessionalById(professionalId);
        setProfessional(data);
      } catch (err) {
        console.error(err);
      } finally {
        setLoadingProf(false);
      }
    };
    fetchProf();
  }, [professionalId]);

  const onChange = (event: any, selectedDate?: Date) => {
    if (Platform.OS === 'android') {
      setShowPicker(false);
    }

    if (event.type === 'dismissed') {
      if (Platform.OS === 'android') {
        setMode('date');
      }
      return;
    }

    if (event.type === 'set' && selectedDate) {
      if (Platform.OS === 'android') {
        if (mode === 'date') {
          const newDate = new Date(date);
          newDate.setFullYear(
            selectedDate.getFullYear(),
            selectedDate.getMonth(),
            selectedDate.getDate()
          );
          setDate(newDate);

          setMode('time');
          setShowPicker(true);
        } else {
          const newDate = new Date(date);
          newDate.setHours(
            selectedDate.getHours(),
            selectedDate.getMinutes(),
            selectedDate.getSeconds(),
            selectedDate.getMilliseconds()
          );
          setDate(newDate);

          setMode('date');
        }
      } else {
        setDate(selectedDate);
      }
    }
  };

  const handleCreateBooking = async () => {
    if (!description.trim()) {
      Alert.alert('Validation Error', 'Description cannot be empty');
      return;
    }

    if (date <= new Date()) {
      Alert.alert('Error', 'La fecha debe ser futura');
      return;
    }

    const scheduledDate = date.toISOString();

    setLoading(true);
    console.log('BOOKING PAYLOAD:', {
      professionalProfileId: professionalId,
      description,
      scheduledDate,
    })
    try {
      await bookingService.createBooking({
        professionalProfileId: professionalId,
        description,
        scheduledDate,
      });

      Alert.alert('Success', 'Booking created successfully!', [
        { text: 'OK', onPress: () => navigation.navigate('ClientHome') }
      ]);
    } catch (error: any) {
      Alert.alert('Error', error.message || 'Failed to create booking');
    } finally {
      setLoading(false);
    }
  };

  return (
    <View style={styles.container}>
      <Text style={styles.title}>Create Booking</Text>
      <Text style={styles.subtitle}>
        Requesting service from {professionalName || 'Professional'}
      </Text>

      {loadingProf ? (
        <ActivityIndicator size="small" color="#0056b3" style={{ marginBottom: 20 }} />
      ) : professional ? (
        <View style={styles.profileCard}>
          <Text style={styles.profRating}>⭐ {professional.rating?.toFixed(1) || '0.0'} ({professional.recentReviews?.length || 0} recent reviews)</Text>
          <Text style={styles.profPrice}>${professional.hourlyPrice}/hr</Text>
          {professional.recentReviews && professional.recentReviews.length > 0 && (
            <View style={styles.reviewsContainer}>
              <Text style={styles.reviewsTitle}>Recent Reviews:</Text>
              {professional.recentReviews.map((r: any) => (
                <View key={r.id} style={styles.reviewItem}>
                  <Text style={styles.reviewRating}>⭐ {r.rating}/5</Text>
                  {r.comment ? <Text style={styles.reviewComment}>"{r.comment}"</Text> : null}
                </View>
              ))}
            </View>
          )}
        </View>
      ) : null}

      <Text style={styles.label}>Description of work</Text>
      <TextInput
        style={[styles.input, styles.textArea]}
        placeholder="E.g. I need to fix the electrical panel..."
        value={description}
        onChangeText={setDescription}
        multiline
        numberOfLines={4}
      />

      <Text style={styles.label}>Scheduled Date</Text>
      <TouchableOpacity
        style={styles.datePickerButton}
        onPress={() => {
          setMode('date');
          setShowPicker(true);
        }}
      >
        <Text style={styles.dateText}>{date.toLocaleString()}</Text>
      </TouchableOpacity>

      {showPicker && (
        <DateTimePicker
          value={date}
          mode={mode}
          display="default"
          onChange={onChange}
        />
      )}

      <TouchableOpacity
        style={[styles.button, loading && styles.buttonDisabled]}
        onPress={handleCreateBooking}
        disabled={loading}
      >
        {loading ? <ActivityIndicator color="#fff" /> : <Text style={styles.buttonText}>Crear Reserva</Text>}
      </TouchableOpacity>

      <TouchableOpacity
        style={styles.cancelButton}
        onPress={() => navigation.goBack()}
        disabled={loading}
      >
        <Text style={styles.cancelButtonText}>Cancel</Text>
      </TouchableOpacity>
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    padding: 20,
    backgroundColor: '#fff',
    paddingTop: 50,
  },
  title: {
    fontSize: 24,
    fontWeight: 'bold',
    color: '#333',
    marginBottom: 5,
  },
  subtitle: {
    fontSize: 16,
    color: '#666',
    marginBottom: 25,
  },
  label: {
    fontSize: 14,
    fontWeight: '600',
    marginBottom: 8,
    color: '#333',
  },
  input: {
    borderWidth: 1,
    borderColor: '#ddd',
    padding: 12,
    borderRadius: 8,
    marginBottom: 20,
    fontSize: 16,
    backgroundColor: '#f9f9f9',
  },
  datePickerButton: {
    borderWidth: 1,
    borderColor: '#ddd',
    padding: 12,
    borderRadius: 8,
    marginBottom: 20,
    backgroundColor: '#f9f9f9',
    justifyContent: 'center',
  },
  dateText: {
    fontSize: 16,
    color: '#333',
  },
  textArea: {
    height: 100,
    textAlignVertical: 'top',
  },
  button: {
    backgroundColor: '#0056b3',
    padding: 15,
    borderRadius: 8,
    alignItems: 'center',
    marginBottom: 15,
  },
  buttonDisabled: {
    backgroundColor: '#a0c4e8',
  },
  buttonText: {
    color: '#fff',
    fontSize: 18,
    fontWeight: 'bold',
  },
  cancelButton: {
    padding: 15,
    alignItems: 'center',
  },
  cancelButtonText: {
    color: '#666',
    fontSize: 16,
  },
  profileCard: {
    backgroundColor: '#f8f9fa',
    padding: 15,
    borderRadius: 8,
    marginBottom: 20,
    borderWidth: 1,
    borderColor: '#e9ecef'
  },
  profRating: {
    fontSize: 16,
    fontWeight: 'bold',
    marginBottom: 5
  },
  profPrice: {
    fontSize: 16,
    color: '#0056b3',
    fontWeight: 'bold',
    marginBottom: 10
  },
  reviewsContainer: {
    marginTop: 10,
    borderTopWidth: 1,
    borderTopColor: '#dee2e6',
    paddingTop: 10
  },
  reviewsTitle: {
    fontWeight: 'bold',
    marginBottom: 5,
    color: '#495057'
  },
  reviewItem: {
    marginBottom: 8,
    backgroundColor: '#fff',
    padding: 8,
    borderRadius: 6
  },
  reviewRating: {
    fontSize: 12,
    fontWeight: 'bold',
    color: '#ffc107'
  },
  reviewComment: {
    fontSize: 12,
    color: '#6c757d',
    fontStyle: 'italic',
    marginTop: 2
  }
});
