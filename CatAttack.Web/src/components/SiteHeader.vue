<script setup lang="ts">
import { onMounted, onBeforeUnmount, ref, watch } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import logo from '@artwork/CATTACK-logo.png'

const auth = useAuthStore()
const route = useRoute()
const router = useRouter()
const menu = ref<HTMLDetailsElement>()
const links = [
  { route: 'home', label: 'Home' },
  { route: 'battle', label: 'Battle Arena' },
  { route: 'collection', label: 'Collection' },
  { route: 'shop', label: 'Shop' },
]
function closeMenu() { if (menu.value) menu.value.open = false }
function outsideMenu(event: PointerEvent) {
  if (event.target instanceof Node && !menu.value?.contains(event.target)) closeMenu()
}
function escapeMenu() {
  const summary = menu.value?.querySelector('summary')
  closeMenu()
  summary?.focus()
}
async function logOut() {
  closeMenu()
  auth.signOut()
  await router.replace({ name: 'home' })
}
watch(() => route.fullPath, closeMenu)
onMounted(() => document.addEventListener('pointerdown', outsideMenu))
onBeforeUnmount(() => document.removeEventListener('pointerdown', outsideMenu))
</script>

<template>
  <header class="site-header" :class="{ 'has-player': auth.isAuthenticated }">
    <RouterLink class="site-brand" :to="{ name: 'home' }" aria-label="CATTACK home">
      <img :src="logo" alt="CATTACK" width="3229" height="1082" />
    </RouterLink>
    <nav aria-label="Main navigation">
      <RouterLink v-for="link in links" :key="link.route" :to="{ name: link.route }" exact-active-class="is-active" :class="{ 'is-active': (link.route === 'collection' && route.path.startsWith('/collection/')) || (link.route === 'home' && ['login', 'register'].includes(String(route.name))) }">{{ link.label }}</RouterLink>
    </nav>
    <details v-if="auth.isAuthenticated" ref="menu" class="player-dropdown" @keydown.esc.prevent.stop="escapeMenu">
      <summary><span :title="auth.player!.username">{{ auth.player!.username }}</span><span class="dropdown-arrow" aria-hidden="true"></span></summary>
      <nav class="player-actions" aria-label="Player account">
        <RouterLink :to="{ name: 'collection' }">My collection</RouterLink>
        <RouterLink :to="{ name: 'settings' }">Settings</RouterLink>
        <button type="button" @click="logOut">Log out</button>
      </nav>
    </details>
  </header>
</template>

<style scoped>
.site-header { position: sticky; top: 0; z-index: 20; background: var(--surface); display: grid; grid-template-columns: 8.125rem minmax(0, 1fr); align-items: center; gap: 1.75rem; min-height: var(--header-height); border-bottom: 0.1875rem solid var(--frame); }
.site-header.has-player { grid-template-columns: 8.125rem minmax(0, 1fr) 8.5rem; }
.site-brand img { display: block; width: 100%; height: auto; image-rendering: pixelated; }
.site-header > nav { display: flex; justify-content: space-between; gap: 0.75rem; max-width: 29rem; }
.site-header > nav a { display: grid; align-items: center; position: relative; min-height: 3.0625rem; font-size: 1.25rem; white-space: nowrap; }
.has-player > nav a { font-size: 1.125rem; }
.site-header > nav a:hover, .site-header > nav a.is-active { color: #fff3a8; }
.site-header > nav a.is-active::after { position: absolute; content: ''; height: 0.1875rem; background: #ffe96b; inset: auto 0 -0.1875rem; }
.player-dropdown { position: relative; min-width: 0; font-size: 0.6875rem; }
summary { display: flex; align-items: center; justify-content: space-between; gap: 0.5rem; border: 0.125rem solid #b7aaa0; padding: 0.25rem 0.5rem; background: #171719; cursor: pointer; list-style: none; font-family: "Pixelify Sans", monospace; text-transform: uppercase; }
summary::-webkit-details-marker { display: none; }
summary > span:first-child { overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.dropdown-arrow { width: 0; height: 0; border-inline: 0.375rem solid transparent; border-top: 0.375rem solid #ddd; }
.player-actions { position: absolute; top: calc(100% + 0.25rem); right: 0; display: grid; width: max(100%, 10rem); border: 1px solid #b7aaa0; padding: 0.25rem; background: #171719; box-shadow: 0 0.5rem 1rem #0008; }
.player-actions a, .player-actions button { padding: 0.5rem; text-align: left; cursor: pointer; }
.player-actions a:hover, .player-actions button:hover { color: var(--gold); background: var(--button); }
@media (max-width: 1100px) {
  .site-header { grid-template-columns: 6.875rem minmax(0, 1fr); gap: 1rem; }
  .site-header.has-player { grid-template-columns: 6.875rem minmax(0, 1fr) 8.5rem; }
  .site-header > nav a, .has-player > nav a { font-size: 1rem; }
}
@media (max-width: 640px) {
  .site-header, .site-header.has-player { grid-template-columns: minmax(0, 1fr) minmax(0, 9.5rem); gap: 0; padding-top: 0.5rem; }
  .site-brand { width: 7.5rem; }
  .site-header > nav { grid-row: 2; grid-column: 1 / -1; max-width: none; }
  .site-header > nav a, .has-player > nav a { min-height: 2.75rem; font-size: 0.875rem; }
  .player-dropdown { grid-row: 1; grid-column: 2; font-size: 0.75rem; }
  .player-actions a, .player-actions button { min-height: 2.75rem; }
}
</style>
