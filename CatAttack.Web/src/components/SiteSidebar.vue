<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink } from 'vue-router'
import HomeLeaderboard from '@/components/home/HomeLeaderboard.vue'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const panels = {
  tutorials: { title: 'Getting started', text: 'Create an account and choose your Starter Cat. Visit your collection to get to know your hero, then head to the Battle Arena to train, earn XP, and grow stronger.' },
  lore: { title: 'A world of adventure', text: 'Welcome to CATTACK, a world of Hero Cats with their own abilities and playstyles. Choose your first companion and build your collection as your adventure unfolds.' },
  community: { title: 'The Community', text: 'A new community of cat adventurers is on its way. Community links will be announced here when they are ready. Keep an eye on News & Updates!' },
}
const activePanel = ref<keyof typeof panels>('tutorials')
const infoDialog = ref<HTMLDialogElement>()
function showPanel(panel: keyof typeof panels) {
  activePanel.value = panel
  infoDialog.value?.showModal()
}
</script>

<template>
  <aside class="site-sidebar" aria-label="Player links and leaderboard">
    <nav class="quick-links" aria-label="Explore CATTACK">
      <template v-if="!auth.isAuthenticated">
        <RouterLink :to="{ name: 'login' }" exact-active-class="is-active">Log In</RouterLink>
        <RouterLink :to="{ name: 'register' }" exact-active-class="is-active">Sign Up</RouterLink>
      </template>
      <button type="button" @click="showPanel('tutorials')">View Tutorials</button>
      <button type="button" @click="showPanel('lore')">Read Site Lore</button>
      <RouterLink :to="{ name: 'home', hash: '#news' }">Announcements</RouterLink>
      <button type="button" @click="showPanel('community')">The Community</button>
    </nav>
    <HomeLeaderboard />
    <dialog ref="infoDialog" class="site-dialog" aria-labelledby="info-title">
      <h2 id="info-title" class="section-title">{{ panels[activePanel].title }}</h2>
      <p>{{ panels[activePanel].text }}</p>
      <form method="dialog"><button class="site-button">Close</button></form>
    </dialog>
  </aside>
</template>

<style scoped>
.site-sidebar { border-right: 0.125rem solid var(--frame); padding: 0.5rem 0.75rem 2.5rem 0; }
.quick-links { display: grid; gap: 0.625rem; padding-left: 1rem; }
.quick-links a, .quick-links button { display: grid; min-height: 1.4375rem; place-items: center; padding: 0.25rem; border: 1px solid transparent; background: var(--button); font-size: 0.625rem; font-weight: 700; text-align: center; cursor: pointer; }
.quick-links .is-active { border-color: var(--gold-border); color: #fff3a8; }
.quick-links :is(a, button):hover { background: var(--button-hover); color: var(--gold); }
@media (max-width: 1100px) { .quick-links { padding-left: 0; } }
@media (max-width: 640px) {
  .site-sidebar { border-right: 0; border-top: 1px solid var(--frame); padding: 1.125rem 0; }
  .quick-links { grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 0.5rem; }
  .quick-links a, .quick-links button { min-height: 2.25rem; font-size: 0.75rem; }
}
</style>
