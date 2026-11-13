import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // En dev, les appels /api/* partent vers le backend .NET (profil "http" de launchSettings.json).
    proxy: {
      '/api': 'http://localhost:5299',
    },
  },
})
