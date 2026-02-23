import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5174, // Tu puerto actual de frontend
    proxy: {
      '/api': {
        target: 'http://localhost:5174', // 👈 PON AQUÍ EL PUERTO DE TU BACKEND C#
        changeOrigin: true,
        secure: false,
      }
    }
  }
})