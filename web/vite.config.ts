// Builds the console and, in development, serves it with the API on the same origin, as in
// the real system, where the API serves these files.
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Loopback only, on the ports of AGENTS.md. A busy port is an error, not a silent change.
const local = { host: '127.0.0.1', port: 4330, strictPort: true }

export default defineConfig({
  plugins: [react()],
  server: { ...local, proxy: { '/api': 'http://127.0.0.1:4333' } },
  preview: local,
})
