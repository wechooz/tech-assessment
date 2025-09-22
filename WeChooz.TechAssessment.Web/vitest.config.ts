import { defineConfig } from 'vitest/config'
import react from '@vitejs/plugin-react'
import path from 'path'
export default defineConfig({
  plugins: [react()],
  test: {
    globals: true,
    environment: 'jsdom',
    setupFiles: ['./src/test/setup.ts'],
    css: true,
  },
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './ClientApp/src'),
      '@/components': path.resolve(__dirname, './ClientApp/src/components'),
      '@/pages': path.resolve(__dirname, './ClientApp/src/pages'),
      '@/hooks': path.resolve(__dirname, './ClientApp/src/hooks'),
      '@/utils': path.resolve(__dirname, './ClientApp/src/utils'),
      '@/types': path.resolve(__dirname, './ClientApp/src/types'),
      '@/store': path.resolve(__dirname, './ClientApp/src/store'),
      '@/api': path.resolve(__dirname, './ClientApp/src/api'),
    },
  },
})
