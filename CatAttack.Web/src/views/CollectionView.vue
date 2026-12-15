<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import { mdiChevronDown, mdiMagnify } from '@mdi/js'
import CatPortrait from '@/components/CatPortrait.vue'
import { api } from '@/services/api'
import type { CatCharacter } from '@/types/api'

const route = useRoute()
const cats = ref<CatCharacter[]>([])
const search = ref('')
const loading = ref(true)
const loadFailed = ref(false)
const ownedCount = computed(() => cats.value.filter(cat => cat.level !== null).length)
const visibleCats = computed(() => cats.value
  .filter(cat => route.name !== 'owned' || cat.level !== null)
  .filter((cat) => cat.name.toLowerCase().includes(search.value.toLowerCase()))
  .sort((a, b) => Number(b.level !== null) - Number(a.level !== null) || a.id - b.id))

async function loadCollection() {
  loading.value = true
  loadFailed.value = false
  try {
    cats.value = await api.getCatCatalog(sessionStorage.getItem('catattack.token') ?? '')
  } catch {
    loadFailed.value = true
  } finally {
    loading.value = false
  }
}

onMounted(loadCollection)
</script>

<template>
  <section class="collection" aria-labelledby="collection-title">
    <h1 id="collection-title" class="sr-only">Collection</h1>

    <div class="collection-controls">
      <label class="cat-search">
        <span class="sr-only">Search cats</span>
        <svg viewBox="0 0 24 24" aria-hidden="true"><path :d="mdiMagnify" /></svg>
        <input v-model.trim="search" type="search" placeholder="Search cats…" />
      </label>

      <label class="class-filter">
        <span class="sr-only">Cat class</span>
        <select>
          <option>All Classes</option>
        </select>
        <svg viewBox="0 0 24 24" aria-hidden="true"><path :d="mdiChevronDown" /></svg>
      </label>

      <p class="capacity" :aria-label="`${ownedCount} of 24 collection slots used`">{{ ownedCount }}/24</p>
    </div>

    <p v-if="loading" class="no-cats" role="status">Loading your cats…</p>
    <p v-else-if="loadFailed" class="no-cats" role="alert">
      Could not load your collection. <button type="button" class="underline" @click="loadCollection">Try again</button>
    </p>
    <ul v-else class="cat-grid" role="list">
      <li v-for="cat in visibleCats" :key="cat.id" class="cat-card" :title="cat.name" :class="{ 'is-unowned': cat.level === null }">
        <CatPortrait :name="cat.name" :image-path="cat.imagePath" />
        <p>{{ cat.level === null ? 'Unowned' : `Lv. ${cat.level}` }}</p>
      </li>
      <li v-if="visibleCats.length === 0" class="no-cats" role="status">No cats found.</li>
    </ul>
  </section>
</template>

<style scoped>
.collection {
  --search-fill: #202020;
  --search-text: #d0d0dd;
  width: 92%;
  margin-inline: auto;
}

.collection-controls {
  display: grid;
  grid-template-columns: minmax(0, calc(390 * var(--art-unit))) minmax(0, 1fr) auto auto;
  align-items: center;
  gap: clamp(6px, 2.8cqw, 32px);
  margin-bottom: clamp(8px, 1.3cqw, 18px);
  font-size: clamp(11px, 1.62cqw, 40px);
}

.cat-search,
.class-filter,
.capacity {
  display: grid;
  min-height: max(23px, calc(52 * var(--art-unit)));
  align-items: center;
  border: 1px solid #c1b1a7;
  border-radius: 4px;
  padding-inline: clamp(5px, 0.75cqw, 11px);
}

.cat-search {
  grid-template-columns: auto minmax(0, 1fr);
  gap: 5px;
  border-color: var(--search-text);
  background: var(--search-fill);
  color: var(--search-text);
}

.cat-search input {
  width: 100%;
  min-width: 0;
  outline: none;
}

.cat-search input::placeholder {
  color: var(--search-text);
  opacity: 1;
}

.cat-search:focus-within,
.class-filter:focus-within {
  border-color: var(--search-text);
  background: #303038;
  box-shadow: inset 0 -2px var(--search-text);
}

.cat-search svg,
.class-filter svg {
  width: 1.1em;
  height: 1.1em;
  fill: currentColor;
}

.class-filter {
  position: relative;
  grid-column: 3;
  background: var(--game-panel);
}

.class-filter select {
  appearance: none;
  min-width: 0;
  padding-right: 1.25em;
  background: transparent;
  color-scheme: dark;
  cursor: pointer;
  outline: none;
}

.class-filter svg {
  position: absolute;
  right: 4px;
  pointer-events: none;
}

.capacity {
  min-width: calc(112 * var(--art-unit));
  justify-items: center;
}

.cat-grid {
  display: grid;
  width: min(100%, calc(1105 * var(--art-unit)));
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: calc(30 * var(--art-unit));
  margin-inline: auto;
}

.cat-card {
  overflow: hidden;
  border: max(1px, calc(4 * var(--art-unit))) solid var(--game-border);
  background: var(--search-fill);
  text-align: center;
}

.is-unowned {
  color: var(--search-text);
}

.cat-card p {
  padding-block: 0.1em;
  font-size: clamp(12px, 1.95cqw, 48px);
  line-height: 1.15;
}

.no-cats {
  grid-column: 1 / -1;
  padding-block: 8px;
  color: var(--search-text);
  font-size: clamp(12px, 1.62cqw, 40px);
}

@media (max-width: 640px) {
  .collection {
    width: calc(100% - 24px);
  }

  .collection-controls {
    grid-template-columns: minmax(0, 1fr) auto auto;
    gap: 6px;
  }

  .class-filter {
    grid-column: 2;
  }

  .cat-search,
  .class-filter,
  .capacity {
    min-height: 32px;
  }

  .cat-grid {
    width: 100%;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 10px;
  }
}
</style>
