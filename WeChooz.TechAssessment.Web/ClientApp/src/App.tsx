import { useEffect } from 'react';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { HomePage } from './pages/public/HomePage';
import { LoginPage } from './pages/admin/LoginPage';
import { NotFoundPage } from './pages/NotFoundPage';
import { AdminRouter } from './components/router/AdminRouter';
import { useAuthStore } from './store/auth';

const AppContent = () => {
  const { checkAuth } = useAuthStore();

  useEffect(() => {
    checkAuth();
  }, [checkAuth]);

  return (
    <Routes>
      <Route path='/' element={<HomePage />} />
      <Route path='/admin/login' element={<LoginPage />} />
      <Route path='/admin' element={<AdminRouter />} />
      <Route path='/admin/*' element={<AdminRouter />} />
      <Route path='*' element={<NotFoundPage />} />
    </Routes>
  );
};

export const App = () => (
  <BrowserRouter future={{ v7_startTransition: true, v7_relativeSplatPath: true }}>
    <AppContent />
  </BrowserRouter>
);
