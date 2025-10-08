import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { User, LoginRequest, UserRole } from '../types/types';
import AdminApiService from '../services/api';

interface AuthContextType {
  user: User | null;
  login: (credentials: LoginRequest) => Promise<void>;
  logout: () => Promise<void>;
  isLoading: boolean;
  isAuthenticated: boolean;
  hasRole: (role: UserRole) => boolean;
  canManageCourses: boolean;
  canManageSessions: boolean;
  canManageParticipants: boolean;
  canManageTrainers: boolean;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

interface AuthProviderProps {
  children: ReactNode;
}

export const AuthProvider: React.FC<AuthProviderProps> = ({ children }) => {
  const [user, setUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const savedUser = localStorage.getItem('admin-user');
    if (savedUser) {
      try {
        const parsedUser = JSON.parse(savedUser);
        console.log('Loaded user from localStorage:', parsedUser);

        if (parsedUser && parsedUser.login && parsedUser.role &&
           (parsedUser.role === 'formation' || parsedUser.role === 'sales')) {
          setUser(parsedUser);
        } else {
          console.warn('Invalid user data in localStorage, clearing...');
          localStorage.removeItem('admin-user');
        }
      } catch (error) {
        console.error('Error parsing user data from localStorage:', error);
        localStorage.removeItem('admin-user');
      }
    }
    setIsLoading(false);
  }, []);
  const login = async (credentials: LoginRequest) => {
    setIsLoading(true);
    try {
      const userData = await AdminApiService.login(credentials);
      setUser(userData);
      localStorage.setItem('admin-user', JSON.stringify(userData));
    } catch (error) {
      throw error;
    } finally {
      setIsLoading(false);
    }
  };

  const logout = async () => {
    setIsLoading(true);
    try {
      await AdminApiService.logout();
    } catch (error) {
      console.error('Logout error:', error);
    } finally {
      setUser(null);
      localStorage.removeItem('admin-user');
      setIsLoading(false);
    }
  };

  const hasRole = (role: UserRole): boolean => {
    return user?.role === role;
  };

  const isAuthenticated = !!user;
  const canManageCourses = hasRole('formation');
  const canManageSessions = hasRole('formation');
  const canManageParticipants = isAuthenticated;
  const canManageTrainers = hasRole('formation');

  const value: AuthContextType = {
    user,
    login,
    logout,
    isLoading,
    isAuthenticated,
    hasRole,
    canManageCourses,
    canManageSessions,
    canManageParticipants,
    canManageTrainers,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

export const useAuth = (): AuthContextType => {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};
