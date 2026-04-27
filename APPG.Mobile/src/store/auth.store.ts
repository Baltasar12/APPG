import { create } from 'zustand';
import { User } from '../types/models';
import { Role } from '../types/enums';
import * as SecureStore from 'expo-secure-store';

interface AuthState {
  token: string | null;
  user: User | null;
  role: Role | null;
  login: (token: string, user: User) => Promise<void>;
  logout: () => Promise<void>;
}

export const useAuthStore = create<AuthState>((set) => ({
  token: null,
  user: null,
  role: null,
  
  login: async (token: string, user: User) => {
    await SecureStore.setItemAsync('token', token);
    set({ token, user, role: user.role });
  },

  logout: async () => {
    await SecureStore.deleteItemAsync('token');
    set({ token: null, user: null, role: null });
  }
}));
