import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Under utveckling skickas /api vidare till .NET-API:t, så att frontend och API
// har samma adress i webbläsaren och ingen CORS behövs.
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': 'http://localhost:5162',
    },
  },
})
