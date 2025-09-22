import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { AppProviders } from '@/components/providers/AppProviders';
import { AdminRouter } from '@/components/router/AdminRouter';
import { AuthChecker } from '@/components/auth/AuthChecker';
import { NotFoundPage } from '../pages/NotFoundPage';
import { HttpsEnforcement } from '../utils/httpsEnforcement';

HttpsEnforcement.initialize();
const container = document.getElementById('react-app');
if (!container) throw new Error('Failed to find the root element');
const root = createRoot(container);
root.render(
  <StrictMode>
    <AppProviders>
      <BrowserRouter>
        <AuthChecker>
          <Routes>
            <Route path='/admin/*' element={<AdminRouter />} />
            <Route path='*' element={<NotFoundPage />} />
          </Routes>
        </AuthChecker>
      </BrowserRouter>
    </AppProviders>
  </StrictMode>
);