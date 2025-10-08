import React from 'react';
import { AppShell, LoadingOverlay } from '@mantine/core';
import { AuthProvider, useAuth } from './contexts/AuthContext';
import LoginPage from './pages/LoginPage';
import AdminDashboard from './components/AdminDashboard';

const AdminAppContent: React.FC = () => {
  const { isAuthenticated, isLoading } = useAuth();

  if (isLoading) {
    return <LoadingOverlay visible />;
  }

  if (!isAuthenticated) {
    return <LoginPage />;
  }

  return <AdminDashboard />;
};

const AdminApp: React.FC = () => {
  return (
    <AuthProvider>
      <AppShell padding="md">
        <AdminAppContent />
      </AppShell>
    </AuthProvider>
  );
};

export default AdminApp;
