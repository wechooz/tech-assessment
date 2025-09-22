import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import { authApi } from '../api/auth';
import { notify } from '../utils/notifications';
import type { User } from '../types';
interface AuthState {
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (user: User) => void;
  logout: () => void;
  setLoading: (loading: boolean) => void;
  checkAuth: () => Promise<void>;
}
export const useAuthStore = create<AuthState>()(
  persist(
    (set) => ({
      user: null,
      isAuthenticated: false,
      isLoading: true,
      login: (user) => {
        set({ user, isAuthenticated: true, isLoading: false });
        notify.auth.loginSuccess(user.firstName || user.userName);
      },
      logout: async () => {
        try {
          await authApi.logout();
          notify.auth.logoutSuccess();
        } catch (error) {
        }

        set({ user: null, isAuthenticated: false, isLoading: false });

        localStorage.removeItem('auth-storage');

        window.location.href = '/admin/login';
      },
      setLoading: (isLoading) => set({ isLoading }),
      checkAuth: async () => {
        try {
          set({ isLoading: true });

          const userData = await authApi.getCurrentUser();
          if (userData) {
            const user = {
              id: userData.id,
              userName: userData.email,
              email: userData.email,
              firstName: userData.firstName,
              lastName: userData.lastName,
              role: userData.role
            };
            set({ user, isAuthenticated: true, isLoading: false });
          } else {
            set({ user: null, isAuthenticated: false, isLoading: false });
          }
        } catch (error) {

          set({ user: null, isAuthenticated: false, isLoading: false });
        }
      },
    }),
    {
      name: 'auth-storage',
      partialize: (state) => ({ user: state.user, isAuthenticated: state.isAuthenticated }),
    }
  )
);