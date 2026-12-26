import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import { api, ApiError } from '@/services/api'
import { getStoredToken, storeToken } from '@/services/session'
import type { AuthResponse, PlayerProfile } from '@/types/api'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(getStoredToken())
  const player = ref<PlayerProfile | null>(null)
  const loading = ref(false)
  const profileError = ref(false)
  const isAuthenticated = computed(() => !!token.value && !!player.value)
  let pending: Promise<void> | null = null
  let pendingToken: string | null = null

  function signOut() {
    token.value = null
    player.value = null
    profileError.value = false
    storeToken(null)
  }

  function startSession(response: AuthResponse, remember: boolean) {
    storeToken(response.token, remember)
    token.value = response.token
    player.value = response.user
    profileError.value = false
  }

  async function loadProfile(force = false): Promise<void> {
    if (pending) {
      const requestedToken = pendingToken
      await pending
      if (token.value === requestedToken) return
    }
    const currentToken = token.value
    if (!currentToken || (player.value && !force)) return
    loading.value = true
    profileError.value = false
    pendingToken = currentToken
    pending = (async () => {
      try {
        const profile = await api.getCurrentPlayer(currentToken)
        if (token.value === currentToken) player.value = profile
      } catch (error) {
        if (token.value !== currentToken) return
        if (error instanceof ApiError && error.status === 401) signOut()
        else profileError.value = true
      } finally {
        loading.value = false
        pending = null
        pendingToken = null
      }
    })()
    await pending
  }

  async function syncSession() {
    const stored = getStoredToken()
    if (stored === token.value) return
    token.value = stored
    player.value = null
    await loadProfile()
  }

  return { token, player, loading, profileError, isAuthenticated, signOut, startSession, loadProfile, syncSession }
})
