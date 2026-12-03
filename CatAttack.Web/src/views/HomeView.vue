<script setup lang="ts">
import { ref } from 'vue'
import { api } from '@/services/api'

const apiStatus = ref('not checked')

async function checkApi() {
  try {
    apiStatus.value = (await api.getHealth()).status
  } catch (error) {
    apiStatus.value = error instanceof Error ? error.message : 'unreachable'
  }
}
</script>

<template>
  <h1 class="text-2xl font-bold">Home</h1>
  <p class="mt-4">
    API status: <span class="font-mono">{{ apiStatus }}</span>
    <button class="ml-3 rounded bg-amber-500 px-3 py-1 text-slate-900 hover:bg-amber-400" @click="checkApi">
      Check API
    </button>
  </p>
</template>
