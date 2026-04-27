import React from 'react';
import { createNativeStackNavigator } from '@react-navigation/native-stack';
import { useAuthStore } from '../store/auth.store';
import LoginScreen from '../screens/auth/LoginScreen';
import ProfessionalsListScreen from '../screens/client/ProfessionalsListScreen';
import CreateBookingScreen from '../screens/client/CreateBookingScreen';
import ClientBookingsScreen from '../screens/client/ClientBookingsScreen';
import ProfessionalBookingsScreen from '../screens/professional/ProfessionalBookingsScreen';

export type RootStackParamList = {
  Login: undefined;
  ClientHome: undefined;
  CreateBooking: { professionalId: string; professionalName?: string };
  ClientBookings: undefined;
  ProfessionalHome: undefined;
};

const Stack = createNativeStackNavigator<RootStackParamList>();

export const RootNavigator = () => {
  const token = useAuthStore((state) => state.token);
  const role = useAuthStore((state) => state.role);

  return (
    <Stack.Navigator screenOptions={{ headerShown: false }}>
      {token == null ? (
        // Public Stack
        <Stack.Screen name="Login" component={LoginScreen} />
      ) : role === 'CLIENT' ? (
        // Client Stack
        <>
          <Stack.Screen name="ClientHome" component={ProfessionalsListScreen} />
          <Stack.Screen name="CreateBooking" component={CreateBookingScreen} />
          <Stack.Screen name="ClientBookings" component={ClientBookingsScreen} />
        </>
      ) : (
        // Professional Stack
        <Stack.Screen name="ProfessionalHome" component={ProfessionalBookingsScreen} />
      )}
    </Stack.Navigator>
  );
};
