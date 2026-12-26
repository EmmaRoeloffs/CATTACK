<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, useTemplateRef } from 'vue'
import { heroArtwork } from '@/assets/heroes'
import { api } from '@/services/api'
import { getStoredToken } from '@/services/session'
import type { StarterCat } from '@/types/api'

const emit = defineEmits<{ 'starter-selected': [] }>()
const dialog = useTemplateRef<HTMLDialogElement>('dialog')
const starters = ref<StarterCat[]>([])
const selectedId = ref<number>()
const loading = ref(true)
const saving = ref(false)
const error = ref('')
const selectedCat = computed(() => starters.value.find(cat => cat.id === selectedId.value))

async function loadStarters() {
  loading.value = true
  error.value = ''
  try {
    starters.value = await api.getStarterCats(getStoredToken() ?? '')
  } catch {
    error.value = 'Could not load the starter cats. Please try again.'
  } finally {
    loading.value = false
  }
}

function selectCat(id: number) {
  selectedId.value = id
}

async function confirmStarter() {
  if (!selectedCat.value || saving.value) return
  saving.value = true
  error.value = ''
  const token = getStoredToken() ?? ''
  try {
    await api.chooseStarter(token, selectedCat.value.id)
    emit('starter-selected')
  } catch {
    // A response can be lost after the server saves the cat. Recover the completed selection.
    try {
      if (!(await api.getCurrentPlayer(token)).needsStarter) {
        emit('starter-selected')
        return
      }
    } catch {
      // Keep the selection available while the connection recovers.
    }
    error.value = 'Could not save your choice. Please try again.'
  } finally {
    saving.value = false
  }
}

onMounted(() => {
  dialog.value?.showModal()
  void loadStarters()
})
onBeforeUnmount(() => dialog.value?.close())
</script>

<template>
  <dialog ref="dialog" class="site-dialog starter-dialog" aria-labelledby="starter-title" @cancel.prevent>
    <h1 id="starter-title" class="section-title">Choose your first hero</h1>
    <p>Every adventure starts with a friend. Pick your Starter Cat to begin.</p>
    <p v-if="loading" role="status">Loading starter cats…</p>
    <div v-else class="starter-cards" role="group" aria-label="Starter cats">
      <button v-for="cat in starters" :key="cat.id" class="starter-card" type="button" :aria-label="cat.name" :aria-pressed="selectedId === cat.id" :disabled="saving" @click="selectCat(cat.id)">
        <img v-if="heroArtwork[cat.imagePath]" :src="heroArtwork[cat.imagePath]!.card" :alt="cat.name" width="400" height="600" />
        <span>{{ cat.name }}</span>
      </button>
    </div>
    <p role="status">{{ selectedCat ? selectedCat.name + ' selected' : 'Choose a cat to begin' }}</p>
    <button class="site-button" type="button" :disabled="!selectedCat || saving" @click="confirmStarter">{{ saving ? 'Saving…' : 'Select this cat' }}</button>
    <p v-if="error" role="alert">{{ error }} <button v-if="!starters.length" class="site-button" type="button" @click="loadStarters">Retry</button></p>
  </dialog>
</template>
<style scoped>
.starter-dialog { width: min(45rem, calc(100% - 2rem)); }
.starter-cards { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 1rem; }
.starter-card { display: grid; gap: 0.5rem; padding: 0.3125rem; border: 0.0625rem solid var(--frame); cursor: pointer; text-align: center; font-size: 0.75rem; }
.starter-card img { width: 100%; height: auto; image-rendering: pixelated; }
.starter-card:hover, .starter-card[aria-pressed='true'] { border-color: var(--gold); outline: 0.0625rem solid var(--gold); }
@media (max-width: 640px) { .starter-cards { gap: 0.5rem; } .starter-dialog { padding: 1rem; } .starter-card { font-size: 0.625rem; } }
</style>
