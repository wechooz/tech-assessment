import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { AppProviders } from '../components/providers/AppProviders';
import { LoginPage } from '../pages/admin/LoginPage';
import { HttpsEnforcement } from '../utils/httpsEnforcement';

HttpsEnforcement.initialize();
const container = document.getElementById('react-app');
if (!container) throw new Error('Failed to find the root element');
const root = createRoot(container);
root.render(
  <StrictMode>
    <AppProviders>
      <LoginPage />
    </AppProviders>
  </StrictMode>
);