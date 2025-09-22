import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import path from 'path'
export default defineConfig({
  plugins: [react()],
  root: '.',
  build: {
    outDir: '../wwwroot',
    emptyOutDir: true,
    rollupOptions: {
      input: {
        main: path.resolve(__dirname, 'index.html'),
        login: path.resolve(__dirname, 'login.html')
      }
    }
  },
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
    }
  },
  server: {
    port: 5180,
    host: true,
    proxy: {
      '/api': {
        target: 'https://localhost:7229',
        changeOrigin: true,
        secure: false,
        configure: (proxy) => {
          proxy.on('error', (_err, _req, _res) => {
          });
          proxy.on('proxyReq', (_proxyReq, _req, _res) => {
          });
        },
        rewrite: (path) => path.replace(/^\/api/, '/api')
      }
    }
  }
})