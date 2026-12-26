<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
const route = useRoute()
const titles: Record<string, string> = { battle: 'Battle Arena', shop: 'Shop', team: 'Set Team', skills: 'Skills', settings: 'Settings', leaderboard: 'Leaderboard', discord: 'Community' }
const title = computed(() => titles[String(route.name)] ?? 'More adventures')
</script>
<template>
  <section><h1 class="section-title">{{ title }}</h1><p class="coming-soon">More adventures are on their way. Watch News &amp; Updates for development news.</p></section>
</template>
<style scoped>
.coming-soon { margin-top: 20px; }
</style>
