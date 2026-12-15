<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, useTemplateRef } from 'vue'
import { mdiPlay } from '@mdi/js'
import memo from '@artwork/Memo_The_Guide.png'
import { heroArtwork } from '@/assets/heroes'
import { api } from '@/services/api'
import type { StarterCat } from '@/types/api'

const emit = defineEmits<{ 'starter-selected': [] }>()
const dialog = useTemplateRef<HTMLDialogElement>('dialog')
const starters = ref<StarterCat[]>([])
const selectedId = ref<number>()
const step = ref(0)
const loading = ref(true)
const saving = ref(false)
const error = ref('')
const messages = [
  "Hey there, welcome to CATTACK! My name is Memo. I’ll be guiding you.",
  'Every adventure starts with a friend. Choose Robin Cathood, Shotleg Leo, or Purrtein Max.',
  'Click a card to choose your first hero, then press SELECT THIS CAT. Your new friend will join your collection!',
]
const message = computed(() => messages[step.value])
const selectedCat = computed(() => starters.value.find(cat => cat.id === selectedId.value))

async function loadStarters() {
  loading.value = true
  error.value = ''
  try {
    starters.value = await api.getStarterCats(sessionStorage.getItem('catattack.token') ?? '')
  } catch {
    error.value = 'Could not load the starter cats. Please try again.'
  } finally {
    loading.value = false
  }
}

function selectCat(id: number) {
  selectedId.value = id
  step.value = 2
}

async function confirmStarter() {
  if (!selectedCat.value || saving.value) return
  saving.value = true
  error.value = ''
  const token = sessionStorage.getItem('catattack.token') ?? ''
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
  <dialog ref="dialog" class="tutorial" aria-label="Starter cat tutorial" @cancel.prevent>
    <div class="starter-panel">
      <h1 class="sr-only">Choose your first cat</h1>
      <p v-if="loading" role="status">Loading starter cats…</p>
      <div v-else class="starter-cards" role="group" aria-label="Starter cats">
        <button
          v-for="cat in starters"
          :key="cat.id"
          class="starter-card"
          type="button"
          :aria-label="cat.name"
          :aria-pressed="selectedId === cat.id"
          :disabled="saving"
          @click="selectCat(cat.id)"
        >
          <img v-if="heroArtwork[cat.imagePath]" :src="heroArtwork[cat.imagePath]!.card" :alt="cat.name" width="400" height="600" />
          <span v-else>{{ cat.name }}</span>
        </button>
      </div>
      <button class="confirm-starter" type="button" :disabled="!selectedCat || saving" @click="confirmStarter">
        {{ saving ? 'Saving…' : 'Select this cat' }}
      </button>
      <p class="selection-status" role="status">{{ selectedCat ? selectedCat.name + ' selected' : 'Choose a cat to begin' }}</p>
      <p v-if="error" class="tutorial-error" role="alert">
        {{ error }}
        <button v-if="!starters.length" type="button" @click="loadStarters">Retry</button>
      </p>
    </div>

    <aside class="memo-guide" aria-label="Memo's guide">
      <div class="memo-speech">
        <p aria-live="polite">{{ message }}</p>
        <button v-if="step < messages.length - 1" type="button" aria-label="Continue Memo's guide" @click="step++">
          <svg viewBox="0 0 24 24" aria-hidden="true"><path :d="mdiPlay" /></svg>
        </button>
      </div>
      <div class="memo-portrait">
        <img class="memo" :src="memo" width="394" height="394" alt="Memo, your calico cat guide" />
      </div>
    </aside>
  </dialog>
</template>

<style scoped>
.tutorial {
  --card-height: min(350px, 42dvh, 30vw);
  position: fixed;
  inset: 0;
  width: min(86vw, 1100px);
  max-height: calc(100dvh - 100px);
  margin: auto;
  overflow: visible;
  border: 0;
  padding: 0;
  background: transparent;
  color: #fff;
  font-family: Monocraft, monospace;
  image-rendering: pixelated;
}

.tutorial::backdrop {
  background: rgb(0 0 0 / 45%);
}

.starter-panel {
  display: grid;
  justify-items: center;
  gap: clamp(10px, 2vh, 22px);
  max-height: calc(100dvh - 100px);
  overflow: auto;
  padding: clamp(24px, 3vw, 42px);
  border: 2px solid #009fe8;
  border-radius: 12px;
  background: #060635;
}

.starter-cards {
  display: grid;
  width: 100%;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  justify-items: center;
  align-items: center;
  gap: clamp(12px, 3vw, 40px);
}

.starter-card {
  display: block;
  width: min(100%, calc(var(--card-height) * 2 / 3));
  padding: 0;
  border-radius: 10px;
  cursor: pointer;
  outline: 3px solid transparent;
  outline-offset: 3px;
}

.starter-card img {
  display: block;
  width: 100%;
  height: auto;
  border-radius: inherit;
}

.starter-card:hover,
.starter-card[aria-pressed='true'] {
  outline-color: #ffe95a;
  box-shadow: 0 0 16px rgb(255 233 90 / 25%);
}

.confirm-starter {
  min-height: 38px;
  padding: 0.6em 2em;
  border: 2px solid #ffe95a;
  border-radius: 999px;
  background: #2d281f;
  color: #ffe95a;
  font-size: clamp(12px, 1.4vw, 22px);
  text-transform: uppercase;
  cursor: pointer;
}

.confirm-starter:disabled {
  opacity: 0.6;
  cursor: default;
}

.selection-status,
.tutorial-error {
  text-align: center;
  font-size: clamp(11px, 1vw, 16px);
}

.tutorial-error button {
  cursor: pointer;
  text-decoration: underline;
}

.memo-guide {
  position: fixed;
  right: 3vw;
  bottom: 3dvh;
  display: grid;
  width: min(520px, 46vw);
  grid-template-columns: minmax(0, 1fr) clamp(85px, 8vw, 150px);
  gap: 12px;
  align-items: end;
  pointer-events: none;
}

.memo-speech {
  display: grid;
  width: fit-content;
  max-width: 100%;
  justify-self: end;
  margin-bottom: clamp(60px, 7vw, 125px);
  gap: 5px;
  padding: 12px;
  border-radius: 12px;
  background: rgb(64 64 64 / 96%);
  color: #fff;
  font-size: clamp(12px, 1vw, 16px);
  line-height: 1.5;
  text-align: center;
  pointer-events: auto;
}

.memo-speech button {
  width: 30px;
  height: 30px;
  justify-self: end;
  color: #ffe95a;
  cursor: pointer;
}

.memo-speech svg {
  width: 100%;
  height: 100%;
  fill: currentColor;
}

.memo-portrait {
  position: relative;
  width: 100%;
  aspect-ratio: 157 / 181;
  overflow: hidden;
}

.memo {
  position: absolute;
  top: -52.49%;
  left: -85.35%;
  width: 250.96%;
  max-width: none;
  height: auto;
}

.tutorial :focus-visible {
  outline: 2px solid #fff;
  outline-offset: 3px;
}

@media (max-width: 640px) {
  .tutorial {
    width: calc(100vw - 28px);
    max-height: calc(100dvh - 240px);
    margin-top: max(70px, 14dvh);
  }

  .starter-panel {
    max-height: calc(100dvh - 240px);
    gap: 14px;
    padding: 40px 12px 20px;
  }

  .starter-cards {
    gap: 12px;
  }

  .memo-guide {
    width: min(360px, calc(100vw - 28px));
    right: 14px;
    bottom: 14px;
    grid-template-columns: minmax(0, 1fr) 90px;
  }

  .memo-speech {
    margin-bottom: 65px;
  }
}
</style>
