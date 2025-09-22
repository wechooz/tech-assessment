import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { AppProviders } from '@/components/providers/AppProviders';
import { HomePage } from '@/pages/public/HomePage';
const container = document.getElementById('react-app');
if (!container) throw new Error('Failed to find the root element');
const root = createRoot(container);
root.render(
  <StrictMode>
    <AppProviders>
      <HomePage />
    </AppProviders>
  </StrictMode>
);