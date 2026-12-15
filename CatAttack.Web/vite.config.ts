import { fileURLToPath, URL } from 'node:url'
import { defineConfig, searchForWorkspaceRoot } from 'vite'
import vue from '@vitejs/plugin-vue'
import tailwindcss from '@tailwindcss/vite'

const artwork = fileURLToPath(new URL('../Assets', import.meta.url))

export default defineConfig({
  plugins: [vue(), tailwindcss()],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
      '@artwork': artwork,
    },
  },
  server: {
    fs: { allow: [searchForWorkspaceRoot(process.cwd()), artwork] },
    port: 8080,
    strictPort: true,
    // Polling is needed for file changes to reach Vite through Docker bind mounts on Windows.
    watch: { usePolling: process.env.VITE_USE_POLLING === 'true' },
  },
  build: {
    // Keep room for the Phaser bundle when the battle scene is enabled.
    chunkSizeWarningLimit: 1500,
  },
  preview: {
    port: 8080,
  },
})
