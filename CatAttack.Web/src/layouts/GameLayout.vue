<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { RouterView, useRouter } from 'vue-router'
import StarterCatDialog from '@/components/StarterCatDialog.vue'
import { useAuthStore } from '@/stores/auth'

const router = useRouter()
const auth = useAuthStore()
const collectionVersion = ref(0)
async function loadPlayer() {
  await auth.loadProfile(true)
  if (!auth.token) await router.replace({ name: 'login' })
}
onMounted(loadPlayer)
watch(() => auth.token, token => { if (!token) void router.replace({ name: 'home' }) })
async function starterSelected() {
  await auth.loadProfile(true)
  if (auth.player && !auth.player.needsStarter) {
    collectionVersion.value++
    await router.replace({ name: 'collection' })
  }
}
</script>
<template>
  <main id="main-content" class="game-content">
    <p v-if="auth.profileError" role="alert">Could not load your player profile. <button class="site-button" type="button" @click="loadPlayer">Try again</button></p>
    <p v-else-if="!auth.player" role="status">Loading player…</p>
    <RouterView v-else :key="collectionVersion" />
    <StarterCatDialog v-if="auth.player?.needsStarter && !auth.profileError" @starter-selected="starterSelected" />
  </main>
</template>
<style scoped>
.game-content { --art-unit: 0.0375rem; --game-panel: var(--surface); --game-gold: var(--gold); --game-border: var(--gold-border); container-type: inline-size; min-width: 0; padding-block: 1.5rem 3.75rem; font-size: 0.875rem; }
</style>
