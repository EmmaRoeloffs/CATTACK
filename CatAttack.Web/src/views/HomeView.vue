<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { mdiVolumeHigh, mdiVolumeOff } from '@mdi/js'
import '@fontsource/monocraft/latin-400.css'
import background from '@artwork/Background-image.png'
import logo from '@artwork/CATTACK-logo.png'
import { api, ApiError } from '@/services/api'
import { useAppStore } from '@/stores/app'
import type { LeaderboardEntry } from '@/types/api'

const app = useAppStore()
const route = useRoute()
const router = useRouter()
const isLogin = computed(() => route.name === 'login')
const username = ref('')
const password = ref('')
const submitting = ref(false)
const authError = ref('')
const leaderboard = ref<LeaderboardEntry[]>([])
const leaderboardStatus = ref('Loading players…')

watch(isLogin, () => {
  password.value = ''
  authError.value = ''
})

onMounted(async () => {
  try {
    leaderboard.value = await api.getLeaderboard()
    leaderboardStatus.value = leaderboard.value.length ? '' : 'No ranked players yet.'
  } catch {
    leaderboardStatus.value = 'Leaderboard unavailable.'
  }
})

async function submitAccount() {
  if (submitting.value) return

  const loggingIn = isLogin.value
  submitting.value = true
  authError.value = ''

  try {
    const { token } = loggingIn
      ? await api.login(username.value, password.value)
      : await api.register(username.value, password.value)
    sessionStorage.setItem('catattack.token', token)
    await router.push({ name: 'collection' })
  } catch (error) {
    if (loggingIn !== isLogin.value) return

    const status = error instanceof ApiError ? error.status : undefined
    if (loggingIn) {
      authError.value = status === 401 ? 'Invalid player name or password.' : 'Could not log in. Try again.'
    } else {
      authError.value = status === 409 ? 'Player name is already in use.' : 'Could not register. Try again.'
    }
  } finally {
    submitting.value = false
  }
}
</script>

<template>
  <main class="start-screen" :style="{ backgroundImage: `url(${background})` }">
    <h1 class="game-logo">
      <img :src="logo" alt="CATTACK" width="3229" height="1082" />
    </h1>

    <button
      class="sound-toggle"
      type="button"
      aria-label="Mute game audio"
      :aria-pressed="app.soundMuted"
      @click="app.soundMuted = !app.soundMuted"
    >
      <svg viewBox="0 0 24 24" aria-hidden="true">
        <path :d="app.soundMuted ? mdiVolumeOff : mdiVolumeHigh" />
      </svg>
    </button>

    <form class="account-form" :aria-label="isLogin ? 'Log in' : 'Create an account'" @submit.prevent="submitAccount">
      <label class="sr-only" for="player-name">Player name</label>
      <input
        id="player-name"
        v-model.trim="username"
        name="username"
        autocomplete="username"
        autocapitalize="none"
        spellcheck="false"
        placeholder="Player name.."
        :pattern="isLogin ? undefined : '[a-zA-Z0-9_]{3,32}'"
        :title="isLogin ? undefined : 'Use 3 to 32 letters, digits or underscores.'"
        maxlength="32"
        required
      />
      <label class="sr-only" for="player-password">Password</label>
      <input
        id="player-password"
        v-model="password"
        name="password"
        type="password"
        :autocomplete="isLogin ? 'current-password' : 'new-password'"
        placeholder="Password.."
        :minlength="isLogin ? undefined : 8"
        :maxlength="isLogin ? undefined : 128"
        required
      />
      <button class="play-button" type="submit" :disabled="submitting">
        {{ isLogin ? (submitting ? 'Logging in…' : 'Log in') : (submitting ? 'Creating account…' : 'Start playing') }}
      </button>
      <p class="account-link">
        <template v-if="isLogin">New player? <RouterLink :to="{ name: 'home' }">Register here</RouterLink></template>
        <template v-else>Or log in <RouterLink :to="{ name: 'login' }">here</RouterLink></template>
      </p>
      <p v-if="authError" class="form-error" role="alert">{{ authError }}</p>
    </form>

    <aside class="leaderboard" aria-labelledby="leaderboard-title">
      <h2 id="leaderboard-title">Players leaderboard</h2>
      <ol v-if="leaderboard.length" role="list">
        <li v-for="(player, index) in leaderboard" :key="player.username">
          <span>{{ index + 1 }}</span>
          <span class="ranked-player" :title="player.username">{{ player.username }}</span>
        </li>
      </ol>
      <p v-else role="status">{{ leaderboardStatus }}</p>
    </aside>
  </main>
</template>

<style scoped>
.start-screen {
  --frame: #c1b1a7;
  --panel: #403a33;
  --field: #2d281f;
  --gold: #ffe95a;
  --blue: #06185c;
  --link-blue: #9dc9ff;
  --ui-unit: min(2px, calc(100vw / 320), calc(100dvh / 590));
  --width-unit: var(--ui-unit);
  --logo-width: calc(340 * var(--ui-unit));
  --panel-border: calc(2 * var(--ui-unit));
  --account-height: calc(238 * var(--ui-unit));
  display: grid;
  height: 100dvh;
  grid-template-columns: minmax(0, 1fr);
  grid-template-rows: auto minmax(max-content, 1fr) var(--account-height) minmax(max-content, 1fr);
  grid-template-areas:
    'sound'
    'logo'
    'account'
    'leaderboard';
  align-items: start;
  justify-items: center;
  gap: calc(10 * var(--ui-unit));
  overflow: clip;
  padding: calc(6 * var(--ui-unit)) clamp(12px, 2.27vw, 42px) calc(8 * var(--ui-unit));
  background-color: var(--blue);
  background-position: 58% center;
  background-size: cover;
  image-rendering: pixelated;
  color: var(--gold);
  font-family: Monocraft, monospace;
  font-synthesis: none;
  line-height: 1.25;
}

.game-logo {
  grid-area: logo;
  align-self: end;
  width: min(100%, var(--logo-width));
}

.game-logo img {
  display: block;
  width: 100%;
  height: auto;
}

.sound-toggle {
  grid-area: sound;
  justify-self: end;
  display: grid;
  width: calc(48 * var(--ui-unit));
  height: calc(48 * var(--ui-unit));
  place-items: center;
  border: var(--panel-border) solid var(--frame);
  background: var(--panel);
  cursor: pointer;
}

.sound-toggle svg {
  width: 100%;
  height: 100%;
  fill: currentColor;
}

.account-form {
  grid-area: account;
  display: grid;
  width: min(100%, calc(268 * var(--width-unit)));
  gap: calc(8 * var(--ui-unit));
  padding: calc(14 * var(--ui-unit)) calc(18 * var(--width-unit));
  border: var(--panel-border) solid var(--frame);
  background: var(--panel);
  font-size: calc(18 * var(--ui-unit));
}

.account-form input,
.play-button {
  width: 100%;
  min-width: 0;
  min-height: calc(40 * var(--ui-unit));
  border: var(--panel-border) solid var(--frame);
  border-radius: 999px;
  padding: calc(4 * var(--ui-unit)) calc(8 * var(--ui-unit));
  text-align: center;
}

.account-form input {
  background: var(--field);
}

.account-form input::placeholder {
  color: var(--gold);
  opacity: 0.72;
  text-transform: uppercase;
}

.play-button {
  border-color: var(--field);
  background: var(--blue);
  cursor: pointer;
  text-transform: uppercase;
}

.play-button:disabled {
  cursor: wait;
}

.play-button:enabled:hover,
.sound-toggle:hover {
  filter: brightness(1.2);
}

.start-screen :focus-visible {
  outline: 2px solid var(--gold);
  outline-offset: 3px;
}

.form-error,
.account-link {
  text-align: center;
  font-size: calc(12 * var(--ui-unit));
}

.account-link a {
  color: var(--link-blue);
  text-decoration: underline;
}

.leaderboard {
  grid-area: leaderboard;
  width: min(100%, calc(176 * var(--width-unit)));
  min-height: calc(124 * var(--ui-unit));
  border: var(--panel-border) solid rgb(193 177 167 / 55%);
  padding: calc(8 * var(--ui-unit)) calc(4 * var(--ui-unit)) calc(10 * var(--ui-unit));
  background: rgb(64 58 51 / 90%);
  font-size: calc(13 * var(--ui-unit));
  text-transform: uppercase;
}

.leaderboard h2 {
  margin-bottom: calc(8 * var(--ui-unit));
  font-size: calc(12 * var(--ui-unit));
}

.leaderboard ol {
  display: grid;
  gap: calc(4 * var(--ui-unit));
  color: white;
}

.leaderboard li {
  display: flex;
  gap: calc(3 * var(--ui-unit));
}

.ranked-player {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

@media (min-width: 760px) and (orientation: landscape), (min-width: 1120px) {
  .start-screen {
    --width-unit: min(2px, calc(100vw / 550));
    --ui-unit: min(var(--width-unit), calc(100dvh / 455));
    --logo-width: calc(424 * var(--ui-unit));
    grid-template-columns: minmax(max-content, 1fr) minmax(0, var(--logo-width)) minmax(max-content, 1fr);
    grid-template-rows: auto var(--account-height);
    grid-template-areas:
      'leaderboard logo sound'
      'leaderboard account .';
    align-content: center;
    column-gap: calc(10 * var(--ui-unit));
    padding-block: calc(8 * var(--ui-unit));
    background-position: center;
  }

  .game-logo {
    align-self: start;
  }

  .leaderboard {
    justify-self: start;
    width: calc(176 * var(--width-unit));
  }
}
</style>
