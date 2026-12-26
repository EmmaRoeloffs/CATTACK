<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { api } from '@/services/api'
import type { LeaderboardEntry } from '@/types/api'
const players = ref<LeaderboardEntry[]>([])
const loading = ref(true)
const failed = ref(false)
const xp = new Intl.NumberFormat('en-US')
async function load() {
  loading.value = true
  failed.value = false
  try { players.value = (await api.getLeaderboard()).slice(0, 3) }
  catch { failed.value = true }
  finally { loading.value = false }
}
onMounted(load)
</script>
<template>
  <section class="leaderboard" aria-labelledby="leaderboard-title" :aria-busy="loading">
    <h2 id="leaderboard-title">Leaderboard</h2>
    <p v-if="loading" role="status">Loading players…</p>
    <p v-else-if="failed" role="status">Leaderboard unavailable. <button type="button" @click="load">Retry</button></p>
    <ol v-else-if="players.length" role="list">
      <li v-for="(player, index) in players" :key="player.username">
        <span class="rank">#{{ index + 1 }}</span>
        <span class="player-name" :title="player.username">{{ player.username }}</span>
        <span>{{ xp.format(player.experience) }} XP</span>
      </li>
    </ol>
    <p v-else role="status">No ranked players yet.</p>
  </section>
</template>
<style scoped>
.leaderboard { margin-top: 1.3125rem; font-size: 0.5625rem; }
h2 { color: var(--gold); font-size: 0.875rem; text-align: center; margin-bottom: 0.5rem; }
ol { display: grid; gap: 0.375rem; }
li { display: grid; grid-template-columns: 1.125rem minmax(0, 1fr) auto; gap: 0.3125rem; align-items: baseline; }
.rank { color: var(--gold); font-weight: 700; }
.player-name { overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
button { text-decoration: underline; cursor: pointer; }
@media (max-width: 640px) { .leaderboard { max-width: 17.5rem; margin-inline: auto; font-size: 0.6875rem; } }
</style>
