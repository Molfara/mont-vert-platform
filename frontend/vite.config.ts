import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // En dev, les appels /api/* partent vers le backend .NET (profil "http" de launchSettings.json).
    // changeOrigin: false garde l'en-tête Host « localhost:5173 » : le backend construit alors les URL
    // de retour OIDC (/api/identite-acces/signin-oidc) sur l'adresse que voit le navigateur.
    proxy: {
      '/api': { target: 'http://localhost:5299', changeOrigin: false },
    },
  },
})
