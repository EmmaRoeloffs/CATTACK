<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { RouterLink, RouterView, useRoute, useRouter } from 'vue-router'
import { mdiChevronDown, mdiCog, mdiVolumeHigh, mdiVolumeOff } from '@mdi/js'
import '@fontsource/monocraft/latin-400.css'
import forest from '@artwork/Background-2.png'
import logo from '@artwork/CATTACK-logo.png'
import lanterns from '@artwork/Header-lanterns-long.png'
import StarterCatDialog from '@/components/StarterCatDialog.vue'
import discordIcon from '@/assets/discord.svg'
import { api, ApiError } from '@/services/api'
import { useAppStore } from '@/stores/app'
import type { PlayerProfile } from '@/types/api'

const route = useRoute()
const router = useRouter()
const app = useAppStore()
const player = ref<PlayerProfile>()
const profileError = ref(false)
const showStarterDialog = ref(false)
const collectionVersion = ref(0)
const playerName = computed(() => player.value?.username ?? (profileError.value ? 'Player unavailable' : 'Loading player…'))

const gameLinks = [
  { route: 'leaderboard', label: 'Leaderboard' },
  { route: 'battle', label: 'Battle Arena' },
  { route: 'collection', label: 'Collection' },
  { route: 'shop', label: 'Shop' },
]

const collectionLinks = [
  { route: 'collection', label: 'All' },
  { route: 'owned', label: 'Owned' },
  { route: 'team', label: 'Set Team' },
  { route: 'skills', label: 'Skills' },
]

function logOut() {
  sessionStorage.removeItem('catattack.token')
  return router.replace({ name: 'login' })
}

async function loadPlayer() {
  const token = sessionStorage.getItem('catattack.token')
  if (!token) {
    await logOut()
    return
  }

  profileError.value = false
  try {
    player.value = await api.getCurrentPlayer(token)
  } catch (error) {
    if (error instanceof ApiError && error.status === 401 && sessionStorage.getItem('catattack.token') === token) {
      await logOut()
      return
    }

    profileError.value = true
  }
}

onMounted(loadPlayer)

watch(player, (profile) => {
  showStarterDialog.value = profile?.needsStarter ?? false
})

async function starterSelected() {
  await loadPlayer()
  if (player.value && !player.value.needsStarter) {
    showStarterDialog.value = false
    collectionVersion.value++
    await router.replace({ name: 'collection' })
  }
}
</script>

<template>
  <div class="game-shell" :style="{ backgroundImage: `url(${forest})` }">
    <div class="game-frame">
      <div class="frame-grid">
        <div class="content-panel" aria-hidden="true"></div>
        <img class="lantern-frame" :src="lanterns" width="1600" height="1800" alt="" />

        <header class="player-bar">
          <RouterLink class="brand" :to="{ name: 'collection' }">
            <img :src="logo" width="3229" height="1082" alt="CATTACK collection" />
          </RouterLink>
          <details class="player-menu">
            <summary>
              <span :title="playerName">{{ playerName }}</span>
              <svg viewBox="0 0 24 24" aria-hidden="true"><path :d="mdiChevronDown" /></svg>
            </summary>
            <button type="button" @click="logOut">Log out</button>
          </details>
        </header>

        <nav class="game-nav" aria-label="Game">
          <RouterLink
            v-for="link in gameLinks"
            :key="link.route"
            :to="{ name: link.route }"
            exact-active-class="is-active"
            :class="{ 'is-active': link.route === 'collection' && route.path.startsWith('/collection/') }"
          >
            {{ link.label }}
          </RouterLink>
        </nav>

        <div class="game-toolbar">
          <nav class="collection-nav" aria-label="Collection">
            <RouterLink
              v-for="link in collectionLinks"
              :key="link.route"
              :to="{ name: link.route }"
              exact-active-class="is-active"
            >
              {{ link.label }}
            </RouterLink>
          </nav>

          <div class="game-tools">
            <RouterLink :to="{ name: 'settings' }" aria-label="Settings" title="Settings">
              <svg viewBox="0 0 24 24" aria-hidden="true"><path :d="mdiCog" /></svg>
            </RouterLink>
            <button
              type="button"
              aria-label="Mute game audio"
              :aria-pressed="app.soundMuted"
              :title="app.soundMuted ? 'Unmute game audio' : 'Mute game audio'"
              @click="app.soundMuted = !app.soundMuted"
            >
              <svg viewBox="0 0 24 24" aria-hidden="true">
                <path :d="app.soundMuted ? mdiVolumeOff : mdiVolumeHigh" />
              </svg>
            </button>
            <RouterLink :to="{ name: 'discord' }" aria-label="Discord" title="Discord">
              <img :src="discordIcon" width="16" height="16" alt="" />
            </RouterLink>
          </div>
        </div>

        <main class="game-content">
          <div v-if="profileError" class="profile-status" role="alert">
            Could not load your player profile.
            <button type="button" @click="loadPlayer">Try again</button>
          </div>
          <p v-else-if="!player" class="profile-status" role="status">Loading player…</p>
          <template v-else>
            <RouterView :key="collectionVersion" />
          </template>
        </main>
      </div>
    </div>
    <StarterCatDialog v-if="showStarterDialog" @starter-selected="starterSelected" />
  </div>
</template>

<style scoped>
.game-shell {
  --game-panel: #161414;
  --game-gold: #ffdc26;
  --game-white: #fff;
  --game-border: #7b5b43;
  min-height: 150dvh;
  background-color: #06185c;
  background-position: center top;
  background-size: cover;
  image-rendering: pixelated;
  color: var(--game-white);
  font-family: Monocraft, monospace;
  font-synthesis: none;
}

.profile-status {
  text-align: center;
}

.profile-status button {
  cursor: pointer;
  text-decoration: underline;
}

.game-frame {
  container-type: inline-size;
  margin-inline: clamp(4px, 0.6vw, 12px);
  overflow: clip;
}

.frame-grid {
  --art-unit: calc(100cqw / 1920);
  --art-top: clamp(24px, 2.5cqw, 56px);
  position: relative;
  isolation: isolate;
  display: grid;
  min-height: max(150dvh, 75cqw);
  grid-template-columns: minmax(0, 1fr) minmax(0, 74.4%) minmax(0, 1fr);
  grid-template-rows:
    calc(var(--art-top) + 145 * var(--art-unit)) calc(82 * var(--art-unit))
    calc(85 * var(--art-unit)) calc(72 * var(--art-unit)) 1fr;
}

.content-panel {
  grid-area: 2 / 2 / -1 / 3;
  background: var(--game-panel);
}

.lantern-frame {
  /* The 1428 px of visible artwork starts after transparent canvas padding. */
  --lantern-unit: calc(100cqw / 1428);
  position: absolute;
  z-index: 1;
  top: calc(var(--art-top) - 492 * var(--lantern-unit));
  left: calc(-120 * var(--lantern-unit));
  width: calc(1600 * var(--lantern-unit));
  max-width: none;
  height: auto;
  pointer-events: none;
}

.player-bar {
  position: absolute;
  z-index: 3;
  inset: 0 clamp(6px, 1vw, 14px) auto;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr);
  align-items: start;
  justify-items: end;
}

.brand {
  width: clamp(90px, 13cqw, 300px);
  margin-left: -4px;
}

.brand img {
  display: block;
  width: 100%;
  height: auto;
}

.player-menu {
  width: max-content;
  min-width: clamp(88px, 12cqw, 280px);
  max-width: min(100%, 36cqw);
  margin-top: clamp(5px, 0.8cqw, 12px);
  font-size: clamp(10px, 1.3cqw, 32px);
  text-transform: uppercase;
}

.player-menu summary,
.player-menu button {
  width: 100%;
  border: 1px solid #c1b1a7;
  padding: clamp(2px, 0.35cqw, 5px) clamp(5px, 0.65cqw, 9px);
  background: var(--game-panel);
  cursor: pointer;
  text-align: left;
}

.player-menu summary {
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto;
  align-items: center;
  gap: 6px;
  list-style: none;
}

.player-menu summary::-webkit-details-marker {
  display: none;
}

.player-menu summary span {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.player-menu svg {
  width: 1.2em;
  height: 1.2em;
  fill: currentColor;
}

.player-menu button {
  text-transform: inherit;
}

.game-nav,
.game-toolbar,
.game-content {
  z-index: 2;
  grid-column: 2;
  min-width: 0;
}

.game-nav {
  display: grid;
  grid-row: 2;
  width: 82%;
  grid-template-columns: repeat(3, minmax(0, 1.75fr)) minmax(0, 1fr);
  justify-self: center;
  gap: calc(19 * var(--art-unit));
}

.game-nav a,
.collection-nav a {
  display: grid;
  min-width: 0;
  place-items: center;
  text-align: center;
  text-transform: uppercase;
}

.game-nav a {
  border: max(1px, calc(2 * var(--art-unit))) solid var(--game-border);
  background: var(--game-panel);
  font-size: clamp(11px, 1.77cqw, 44px);
}

.game-toolbar {
  display: grid;
  grid-row: 4;
  width: calc(1382 * var(--art-unit));
  grid-template-columns: calc(1076 * var(--art-unit)) calc(252 * var(--art-unit));
  justify-self: center;
  gap: calc(28 * var(--art-unit));
}

.collection-nav {
  display: grid;
  grid-template-columns: minmax(0, 215fr) minmax(0, 269fr) minmax(0, 339fr) minmax(0, 220fr);
  gap: calc(11 * var(--art-unit));
  font-size: clamp(11px, 1.8cqw, 44px);
}

.game-tools {
  display: grid;
  grid-template-columns: repeat(3, calc(64 * var(--art-unit)));
  align-items: center;
  justify-content: center;
  gap: calc(26 * var(--art-unit));
}

.game-tools > * {
  display: grid;
  width: 100%;
  aspect-ratio: 1;
  place-items: center;
  border: max(1px, calc(3 * var(--art-unit))) solid #c1b1a7;
  background: #403a33;
  color: #ffe95a;
  cursor: pointer;
}

.game-tools svg,
.game-tools img {
  width: 88%;
  height: 88%;
  fill: currentColor;
}

.game-nav .is-active,
.collection-nav .is-active,
.player-menu button:hover,
.game-nav a:hover,
.collection-nav a:hover {
  color: var(--game-gold);
}

.game-tools .router-link-exact-active,
.game-tools > :hover {
  background: #594c36;
}

.player-bar :focus-visible,
.game-nav :focus-visible,
.game-toolbar :focus-visible {
  outline: 2px solid var(--game-gold);
  outline-offset: 2px;
}

.game-content {
  grid-row: 5;
  padding: clamp(6px, 1.1cqw, 16px) 0 clamp(18px, 3cqw, 42px);
}


@media (max-width: 640px) {
  .frame-grid {
    --art-top: 46px;
    grid-template-columns: 10px minmax(0, 1fr) 10px;
    grid-template-rows: 64px auto 10px auto 1fr;
  }

  .player-menu {
    min-width: 112px;
    max-width: 50cqw;
  }

  .game-nav {
    width: calc(100% - 24px);
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 6px;
  }

  .game-nav a,
  .collection-nav a {
    min-height: 36px;
    padding: 4px;
    font-size: clamp(11px, 3cqw, 14px);
  }

  .game-toolbar {
    width: calc(100% - 24px);
    grid-template-columns: minmax(0, 1fr);
    gap: 8px;
  }

  .collection-nav {
    grid-template-columns: repeat(4, minmax(0, 1fr));
    gap: 5px;
  }

  .collection-nav a {
    border: 1px solid var(--game-border);
    background: #392619;
  }

  .game-tools {
    width: 110px;
    grid-template-columns: repeat(3, minmax(0, 1fr));
    justify-self: end;
    gap: 5px;
  }

}
</style>
