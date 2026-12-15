import { ref, watch } from 'vue'
import { defineStore } from 'pinia'

// Client-side UI state only. Game state (XP, coins, stats, battle results) comes from the API.
export const useAppStore = defineStore('app', () => {
  const appName = ref('Cat Attack')
  const soundMuted = ref(localStorage.getItem('catattack.soundMuted') === 'true')

  watch(soundMuted, (muted) => localStorage.setItem('catattack.soundMuted', String(muted)))

  return { appName, soundMuted }
})
