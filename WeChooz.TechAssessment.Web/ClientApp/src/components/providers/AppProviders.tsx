import React from 'react';
import { MantineProvider } from '@mantine/core';
import { Notifications } from '@mantine/notifications';
import '@mantine/core/styles.css';
import '@mantine/notifications/styles.css';
import { weChoozTheme } from '../../theme';
interface AppProvidersProps {
  children: React.ReactNode;
}
export function AppProviders({ children }: AppProvidersProps) {
  return (
    <MantineProvider theme={weChoozTheme} defaultColorScheme='light'>
      <Notifications
        position='top-right'
        zIndex={999}
        style={{
          marginTop: '70px',
        }}
      />
      {children}
    </MantineProvider>
  );
}
