<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router'
import { useAppStore } from '@/stores/app'

const app = useAppStore()
</script>

<template>
  <RouterView v-if="$route.name === 'home' || $route.name === 'login'" />
  <div v-else class="min-h-screen bg-slate-900 text-slate-100">
    <nav class="flex gap-4 border-b border-slate-700 px-6 py-3">
      <span class="font-bold text-amber-400">{{ app.appName }}</span>
      <RouterLink to="/" class="hover:text-amber-300">Home</RouterLink>
      <RouterLink to="/login" class="hover:text-amber-300">Login</RouterLink>
      <RouterLink to="/dashboard" class="hover:text-amber-300">Dashboard</RouterLink>
      <RouterLink to="/battle" class="hover:text-amber-300">Battle</RouterLink>
    </nav>
    <main class="p-6">
      <RouterView />
    </main>
  </div>
</template>
