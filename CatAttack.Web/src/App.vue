<script setup lang="ts">
import { RouterView, useRoute } from 'vue-router'
import { onMounted, onBeforeUnmount } from 'vue'
import { useAuthStore } from '@/stores/auth'
import SiteHeader from '@/components/SiteHeader.vue'
import RandomCat from '@/components/home/RandomCat.vue'
import banner from '@artwork/Welcome-back.png'
const auth = useAuthStore()
const route = useRoute()
function syncStorage(event: StorageEvent) {
  if (event.key === 'catattack.token' || event.key === null) void auth.syncSession()
}
onMounted(() => {
  void auth.loadProfile()
  window.addEventListener('storage', syncStorage)
})
onBeforeUnmount(() => window.removeEventListener('storage', syncStorage))
</script>
<template>
  <div class="site-shell">
    <a class="skip-link" href="#main-content">Skip to content</a>
    <SiteHeader />
    <div v-if="route.meta.showWelcomeBanner" class="welcome-banner" :style="{ backgroundImage: `url(${banner})` }">
      <p v-if="auth.isAuthenticated" class="welcome-player">Welcome back, {{ auth.player!.username }}!</p>
      <RandomCat />
    </div>
    <RouterView />
  </div>
</template>
