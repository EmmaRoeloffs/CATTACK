<script setup lang="ts">
import { onBeforeUnmount, onMounted, useTemplateRef } from 'vue'
import { destroyGame, startGame } from '@/game'
import { useAppStore } from '@/stores/app'

const container = useTemplateRef<HTMLDivElement>('container')
const app = useAppStore()

onMounted(() => startGame(container.value!, app.soundMuted))
onBeforeUnmount(destroyGame)
</script>

<template>
  <h1 class="mb-4 text-2xl font-bold">Battle</h1>
  <div ref="container" class="mx-auto max-w-4xl overflow-hidden rounded-lg border border-slate-700"></div>
</template>
