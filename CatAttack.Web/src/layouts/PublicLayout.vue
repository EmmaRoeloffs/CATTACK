<script setup lang="ts">
import { RouterView, useRoute } from 'vue-router'
import SiteSidebar from '@/components/SiteSidebar.vue'
const route = useRoute()
</script>
<template>
  <div class="public-grid" :class="{ 'is-account': route.name === 'login' || route.name === 'register' }">
    <SiteSidebar />
    <main id="main-content" class="public-content"><RouterView /></main>
  </div>
</template>
<style scoped>
.public-grid { display: grid; grid-template-columns: 9rem minmax(0, 1fr); gap: 1.25rem; margin-top: 1.75rem; min-height: calc(100dvh - 13rem); }
.public-content { min-width: 0; padding-bottom: 3.75rem; }
@media (max-width: 1100px) { .public-grid { grid-template-columns: 7.8125rem minmax(0, 1fr); gap: 1rem; } }
@media (max-width: 640px) {
  .public-grid { grid-template-columns: minmax(0, 1fr); }
  .is-account .public-content { grid-row: 1; padding-bottom: 0.75rem; }
}
</style>
