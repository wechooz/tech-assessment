import React from 'react';
import ReactDOM from 'react-dom/client';
import { MantineProvider, createTheme } from '@mantine/core';
import App from './App';
import '@mantine/core/styles.css';
import '@mantine/dates/styles.css';

const theme = createTheme({
  primaryColor: 'blue',
  fontFamily: 'Inter, sans-serif',
});

const root = ReactDOM.createRoot(document.getElementById('react-app') as HTMLElement);
root.render(
    <React.StrictMode>
        <MantineProvider theme={theme}>
            <App/>
        </MantineProvider>
    </React.StrictMode>);
