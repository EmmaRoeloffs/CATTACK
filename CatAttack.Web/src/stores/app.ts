import { ref } from 'vue'
import { defineStore } from 'pinia'

// Client-side UI state only. Game state (XP, coins, stats, battle results) comes from the API.
export const useAppStore = defineStore('app', () => {
  const appName = ref('Cat Attack')
  return { appName }
})
