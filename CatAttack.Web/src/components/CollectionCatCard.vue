<script setup lang="ts">
import CatPortrait from '@/components/CatPortrait.vue'
import CatStatBars from '@/components/CatStatBars.vue'
import { heroArtwork } from '@/assets/heroes'
import { collectionKey } from '@/services/collection'
import type { CatCharacter } from '@/types/api'

defineProps<{ cat: CatCharacter }>()
defineEmits<{ inspect: [cat: CatCharacter] }>()
</script>

<template>
  <article class="collection-cat-card" :class="{ 'is-unowned': cat.level === null }" :aria-labelledby="`name-${collectionKey(cat)}`">
    <CatPortrait :name="cat.name" :image-path="cat.imagePath" :unknown="cat.level === null" />
    <h2 :id="`name-${collectionKey(cat)}`">
      <button v-if="cat.level !== null" class="view-cat" type="button" :aria-label="`View ${cat.name}, level ${cat.level}`" @click="$emit('inspect', cat)">{{ cat.name }}</button>
      <span v-else>???</span>
    </h2>
    <p class="cat-tagline">{{ cat.level === null ? 'Unowned' : (heroArtwork[cat.imagePath]?.tagline ?? cat.description) }}</p>
    <CatStatBars :stats="cat.stats" :unknown="cat.level === null" />
  </article>
</template>

<style scoped>
.collection-cat-card {
  position: relative;
  display: grid;
  grid-template-rows: auto auto minmax(1.5rem, 1fr) auto;
  align-content: start;
  min-width: 0;
  padding: 0.5rem;
  border: 1px solid var(--gold-border);
  background: #19212e;
}
.collection-cat-card :deep(.cat-portrait) { aspect-ratio: 1.1; }
h2 { margin-top: 0.375rem; color: var(--gold); font-size: max(0.5625rem, 12px); text-align: center; overflow-wrap: anywhere; }
.view-cat { cursor: pointer; }
.view-cat::after { position: absolute; z-index: 2; content: ''; inset: 0; }
.collection-cat-card:has(.view-cat:hover) { border-color: var(--gold); background: #202a39; }
.collection-cat-card:has(.view-cat:focus-visible) { outline: 2px solid var(--gold); outline-offset: 3px; }
.view-cat:focus-visible { outline: none; }
.cat-tagline { display: -webkit-box; -webkit-box-orient: vertical; -webkit-line-clamp: 2; overflow: hidden; min-height: 1.5rem; padding-top: 0.25rem; margin-bottom: 0.75rem; color: #c4c6cc; font-size: max(0.4375rem, 10px); font-style: italic; line-height: 1.4; text-align: center; }
@media (max-width: 640px) {
  h2 { font-size: 0.75rem; }
  .cat-tagline { font-size: 0.625rem; min-height: 2rem; }
}
</style>
