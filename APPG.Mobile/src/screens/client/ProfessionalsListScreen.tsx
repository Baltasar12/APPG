import React, { useEffect, useState } from 'react';
import { View, Text, FlatList, StyleSheet, ActivityIndicator, TouchableOpacity } from 'react-native';
import { useNavigation } from '@react-navigation/native';
import { NativeStackNavigationProp } from '@react-navigation/native-stack';
import { professionalService } from '../../services/professional.service';
import { ProfessionalProfile } from '../../types/models';
import { useAuthStore } from '../../store/auth.store';
import { RootStackParamList } from '../../navigation';

type NavigationProp = NativeStackNavigationProp<RootStackParamList, 'ClientHome'>;

export default function ProfessionalsListScreen() {
  const [professionals, setProfessionals] = useState<ProfessionalProfile[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const logout = useAuthStore((state) => state.logout);
  const navigation = useNavigation<NavigationProp>();

  useEffect(() => {
    fetchProfessionals();
  }, []);

  const fetchProfessionals = async () => {
    try {
      setLoading(true);
      const data = await professionalService.getProfessionals();
      setProfessionals(data);
      setError(null);
    } catch (err: any) {
      setError(err.message || 'Error fetching professionals');
    } finally {
      setLoading(false);
    }
  };

  const handleLogout = async () => {
    await logout();
  };

  const goToBooking = (item: ProfessionalProfile) => {
    navigation.navigate('CreateBooking', {
      professionalId: item.id,
      professionalName: item.fullName
    });
  };

  const renderItem = ({ item }: { item: ProfessionalProfile }) => (
    <TouchableOpacity style={styles.card} onPress={() => goToBooking(item)}>
      <Text style={styles.name}>{item.fullName}</Text>
      <Text style={styles.desc} numberOfLines={2}>{item.description}</Text>
      <View style={styles.footer}>
        <Text style={styles.price}>${item.hourlyPrice}/hr • ⭐ {item.rating}</Text>
      </View>
    </TouchableOpacity>
  );

  return (
    <View style={styles.container}>
      <View style={styles.header}>
        <Text style={styles.title}>Professionals</Text>
        <View style={styles.headerRight}>
          <TouchableOpacity onPress={() => navigation.navigate('ClientBookings')} style={styles.headerButton}>
            <Text style={styles.headerButtonText}>My Bookings</Text>
          </TouchableOpacity>
          <TouchableOpacity onPress={handleLogout}>
            <Text style={styles.logoutText}>Logout</Text>
          </TouchableOpacity>
        </View>
      </View>

      {loading ? (
        <ActivityIndicator size="large" color="#0056b3" style={styles.loader} />
      ) : error ? (
        <Text style={styles.error}>{error}</Text>
      ) : professionals.length === 0 ? (
        <Text style={styles.empty}>No professionals found.</Text>
      ) : (
        <FlatList
          data={professionals}
          keyExtractor={(item) => item.id}
          renderItem={renderItem}
          contentContainerStyle={styles.list}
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
  headerRight: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 15
  },
  headerButton: {
    backgroundColor: '#0056b3',
    paddingHorizontal: 12,
    paddingVertical: 6,
    borderRadius: 6
  },
  headerButtonText: {
    color: '#fff',
    fontWeight: 'bold',
    fontSize: 14
  },
  logoutText: {
    color: '#dc3545', // changed to red to distinguish from the new blue button
    fontSize: 16,
    fontWeight: 'bold'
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
    marginBottom: 10,
    shadowColor: '#000',
    shadowOpacity: 0.1,
    shadowOffset: { width: 0, height: 2 },
    shadowRadius: 4,
    elevation: 3
  },
  name: {
    fontSize: 18,
    fontWeight: '600',
    marginBottom: 5
  },
  desc: {
    color: '#666',
    marginBottom: 10
  },
  footer: {
    flexDirection: 'row',
    justifyContent: 'space-between'
  },
  price: {
    fontWeight: 'bold',
    color: '#0056b3'
  }
});
