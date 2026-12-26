<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { api, ApiError } from '@/services/api'
import { useAuthStore } from '@/stores/auth'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const isLogin = computed(() => route.name === 'login')
const username = ref('')
const email = ref('')
const password = ref('')
const confirmPassword = ref('')
const remember = ref(false)
const submitting = ref(false)
const authError = ref('')
const recoveryDialog = ref<HTMLDialogElement>()
watch(isLogin, () => { password.value = ''; confirmPassword.value = ''; authError.value = '' })

async function submitAccount() {
  if (submitting.value) return
  authError.value = ''
  if (!isLogin.value && password.value !== confirmPassword.value) {
    authError.value = 'Your passwords do not match.'
    return
  }
  const loggingIn = isLogin.value
  submitting.value = true
  try {
    const response = loggingIn
      ? await api.login(username.value, password.value)
      : await api.register(username.value, email.value, password.value)
    auth.startSession(response, remember.value)
    password.value = ''
    confirmPassword.value = ''
    await router.push({ name: 'home' })
  } catch (error) {
    if (loggingIn !== isLogin.value) return
    const status = error instanceof ApiError ? error.status : undefined
    authError.value = loggingIn
      ? (status === 401 ? 'Invalid email, username or password.' : 'Could not log in. Please try again.')
      : (status === 409 ? 'That username or email is already in use.' : 'Could not sign up. Please try again.')
  } finally { submitting.value = false }
}
</script>

<template>
  <section class="account-panel" aria-labelledby="account-title">
    <h1 id="account-title">{{ isLogin ? 'Log in' : 'Sign up' }}</h1>
    <form class="account-form" :aria-label="isLogin ? 'Log in' : 'Sign up'" :aria-busy="submitting" @submit.prevent="submitAccount">
      <div class="account-fields">
        <label for="player-name">{{ isLogin ? 'Email or Username:' : 'Username:' }}</label>
        <input id="player-name" v-model.trim="username" name="username" autocomplete="username" autocapitalize="none" spellcheck="false" :pattern="isLogin ? undefined : '[a-zA-Z0-9_]{3,32}'" :title="isLogin ? undefined : 'Use 3 to 32 letters, digits or underscores.'" :maxlength="isLogin ? 255 : 32" required :disabled="submitting" />
        <template v-if="!isLogin">
          <label for="player-email">Email:</label>
          <input id="player-email" v-model.trim="email" name="email" type="email" autocomplete="email" maxlength="255" required :disabled="submitting" />
        </template>
        <label for="player-password">Password:</label>
        <input id="player-password" v-model="password" name="password" type="password" :autocomplete="isLogin ? 'current-password' : 'new-password'" :minlength="isLogin ? undefined : 8" maxlength="128" title="Use at least 8 characters." required :disabled="submitting" />
        <template v-if="!isLogin">
          <label for="confirm-password">Re-enter password:</label>
          <input id="confirm-password" v-model="confirmPassword" name="confirm-password" type="password" autocomplete="new-password" minlength="8" maxlength="128" required :disabled="submitting" :aria-invalid="authError === 'Your passwords do not match.'" :aria-describedby="authError ? 'account-error' : undefined" />
        </template>
      </div>
      <label class="remember-session"><input v-model="remember" type="checkbox" name="remember" :disabled="submitting" /><span>Keep me logged in!</span></label>
      <p v-if="authError" id="account-error" class="account-error" role="alert">{{ authError }}</p>
      <button class="account-submit" type="submit" :disabled="submitting">{{ submitting ? 'Please wait…' : (isLogin ? 'Log in' : 'Sign up') }}</button>
      <p v-if="isLogin" class="account-switch">Don’t have an account? <RouterLink :to="{ name: 'register' }">Sign up now</RouterLink></p>
      <p v-else class="account-switch">Already have an account? <RouterLink :to="{ name: 'login' }">Log in now</RouterLink></p>
      <button v-if="isLogin" class="recovery-link" type="button" @click="recoveryDialog?.showModal()">Forgot your password?</button>
    </form>
  </section>
  <dialog ref="recoveryDialog" class="site-dialog" aria-labelledby="recovery-title">
    <h2 id="recovery-title" class="section-title">Password recovery</h2>
    <p>Password recovery is not available yet. If you remember your password, you can log in with either your email address or username.</p>
    <form method="dialog"><button class="site-button">Close</button></form>
  </dialog>
</template>

<style scoped>
.account-panel {
  width: min(100%, 23rem);
  min-height: 20.5rem;
  margin: 0.5rem auto 0;
  padding: 1rem 2.25rem 2.5rem;
  border: 1px solid #9a9187;
  background: #27241e;
}
h1 { margin-bottom: 2.25rem; font-size: 0.875rem; font-weight: 700; text-align: center; }
.account-form { display: grid; justify-items: center; gap: 1rem; }
.account-fields { display: grid; width: 100%; grid-template-columns: max-content minmax(0, 1fr); gap: 0.875rem 1rem; align-items: center; }
.account-fields label { font-size: 0.6875rem; }
.account-fields input { min-width: 0; width: 100%; min-height: 1.4375rem; padding: 0.2rem 0.375rem; border: 1px solid #080808; background: #222; font-size: 0.75rem; }
.remember-session { display: flex; align-items: center; gap: 1rem; margin-top: 0.75rem; font-size: 0.6875rem; cursor: pointer; }
.remember-session input { width: 0.875rem; height: 0.875rem; accent-color: var(--gold); color-scheme: light; }
.account-submit { min-width: 5.5rem; min-height: 1.625rem; padding: 0.25rem 1rem; border: 1px solid #080808; background: #222; color: #90b9e8; font-size: 0.625rem; cursor: pointer; }
.account-submit:hover { background: #333; }
.account-submit:disabled { opacity: 0.6; cursor: wait; }
.account-switch { font-size: 0.625rem; color: #c4c0bb; text-align: center; }
.account-switch a { margin-left: 0.5rem; }
.account-switch a, .recovery-link { color: #90b9e8; }
.account-switch a:hover, .recovery-link:hover { text-decoration: underline; }
.recovery-link { margin-top: 0.75rem; cursor: pointer; font-size: 0.625rem; }
.account-error { font-size: 0.6875rem; color: #ffb5ab; text-align: center; }
@media (max-width: 1100px) { .account-panel { padding-inline: 1.25rem; } }
@media (max-width: 640px) {
  .account-panel { min-height: 23rem; padding: 1.25rem; }
  h1 { font-size: 1.125rem; }
  .account-fields { grid-template-columns: 1fr; gap: 0.5rem; }
  .account-fields label, .remember-session { font-size: 0.875rem; }
  .account-fields input { min-height: 2.5rem; margin-bottom: 0.5rem; font-size: 1rem; }
  .remember-session input { width: 1.125rem; height: 1.125rem; }
  .account-submit { min-height: 2.5rem; font-size: 0.875rem; }
  .account-switch, .recovery-link, .account-error { font-size: 0.8125rem; }
}
</style>
