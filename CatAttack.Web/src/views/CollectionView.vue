<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { mdiChevronDown, mdiMagnify } from '@mdi/js'
import CollectionCatCard from '@/components/CollectionCatCard.vue'
import CatDetails from '@/components/CatDetails.vue'
import { api, ApiError } from '@/services/api'
import { useAuthStore } from '@/stores/auth'
import { collectionCapacity, collectionKey, filterCollection, type OwnershipFilter } from '@/services/collection'
import type { CatCharacter } from '@/types/api'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const cats = ref<CatCharacter[]>([])
const search = ref('')
const loading = ref(true)
const loadFailed = ref(false)
const selectedCat = ref<CatCharacter>()
const detailsDialog = ref<HTMLDialogElement>()
const ownership = computed<OwnershipFilter>({
  get: () => route.name === 'owned' || route.query.ownership === 'owned' ? 'owned' : route.query.ownership === 'unowned' ? 'unowned' : 'all',
  set: value => { void router.replace({ name: 'collection', query: { ...route.query, ownership: value === 'all' ? undefined : value } }) },
})
const ownedCount = computed(() => cats.value.filter(cat => cat.level !== null).length)
const visibleCats = computed(() => filterCollection(cats.value, search.value, ownership.value))

async function loadCollection() {
  const token = auth.token
  if (!token) return
  loading.value = true
  loadFailed.value = false
  try { cats.value = await api.getCatCatalog(token) }
  catch (error) {
    if (error instanceof ApiError && error.status === 401) {
      auth.signOut()
      await router.replace({ name: 'login' })
      return
    }
    loadFailed.value = true
  } finally { loading.value = false }
}
function inspectCat(cat: CatCharacter) {
  selectedCat.value = cat
  detailsDialog.value?.showModal()
}
watch(() => route.fullPath, () => detailsDialog.value?.close())
onMounted(loadCollection)
onBeforeUnmount(() => detailsDialog.value?.close())
</script>

<template>
  <section class="collection" aria-labelledby="collection-title">
    <div class="collection-controls">
      <label class="cat-search">
        <span class="sr-only">Search cats</span>
        <svg viewBox="0 0 24 24" aria-hidden="true"><path :d="mdiMagnify" /></svg>
        <input v-model="search" type="search" placeholder="Search cats…" autocomplete="off" />
      </label>
      <label class="ownership-filter">
        <span class="sr-only">Filter by ownership</span>
        <select v-model="ownership">
          <option value="all">All</option>
          <option value="owned">Owned</option>
          <option value="unowned">Unowned</option>
        </select>
        <svg viewBox="0 0 24 24" aria-hidden="true"><path :d="mdiChevronDown" /></svg>
      </label>
      <p class="capacity" :aria-label="loading || loadFailed ? 'Collection slots unavailable' : `${ownedCount} of ${collectionCapacity} collection slots used`">{{ loading || loadFailed ? '–' : ownedCount }}/{{ collectionCapacity }}</p>
    </div>

    <h1 id="collection-title" class="section-title">Cat collection</h1>
    <p v-if="loading" class="collection-status" role="status">Loading your cats…</p>
    <p v-else-if="loadFailed" class="collection-status" role="alert">Could not load your collection. <button class="retry-button" type="button" @click="loadCollection">Try again</button></p>
    <template v-else>
      <p class="sr-only" role="status">{{ visibleCats.length }} {{ visibleCats.length === 1 ? 'cat' : 'cats' }} shown</p>
      <ul v-if="visibleCats.length" class="cat-grid" role="list">
        <li v-for="cat in visibleCats" :key="collectionKey(cat)">
          <CollectionCatCard :cat="cat" @inspect="inspectCat" />
        </li>
      </ul>
      <div v-else class="collection-status" role="status">
        <p>{{ search.trim() ? 'No cats match your search.' : ownership === 'owned' ? 'No owned cats yet.' : ownership === 'unowned' ? 'You have discovered every cat currently available!' : 'No cats are available yet.' }}</p>
        <button v-if="search || ownership !== 'all'" class="retry-button" type="button" @click="search = ''; ownership = 'all'">Clear filters</button>
      </div>
    </template>
    <dialog ref="detailsDialog" class="site-dialog cat-dialog" aria-label="Cat details">
      <CatDetails v-if="selectedCat" :cat="selectedCat" />
      <form method="dialog"><button class="site-button">Close</button></form>
    </dialog>
  </section>
</template>

<style scoped>
.collection { min-width: 0; padding-inline: 0.625rem; }
.collection-controls {
  display: grid;
  grid-template-columns: minmax(0, 16rem) minmax(0, 9.75rem) auto;
  align-items: center;
  justify-content: end;
  gap: 2.75rem;
  margin-bottom: 1.375rem;
  font-family: "Pixelify Sans", monospace;
  font-size: 1.0625rem;
}
.cat-search, .ownership-filter, .capacity { display: grid; min-height: 2.125rem; align-items: center; border: 0.125rem solid #b7aaa0; border-radius: 0.375rem; background: #151518; }
.cat-search { grid-template-columns: auto minmax(0, 1fr); gap: 0.625rem; padding-inline: 0.5rem; }
.cat-search input { width: 100%; min-width: 0; background: transparent; outline: none; }
.cat-search input::placeholder { color: #f5f5f7; opacity: 1; }
.cat-search:focus-within, .ownership-filter:focus-within { outline: 2px solid var(--gold); outline-offset: 3px; }
.cat-search svg, .ownership-filter svg { width: 1.375rem; height: 1.375rem; fill: currentColor; }
.ownership-filter { position: relative; }
.ownership-filter select { appearance: none; width: 100%; min-width: 0; min-height: 1.875rem; padding: 0.125rem 2rem 0.125rem 0.75rem; background: transparent; text-align: center; text-transform: uppercase; cursor: pointer; outline: none; }
.ownership-filter option { background: #151518; }
.ownership-filter svg { position: absolute; right: 0.5rem; pointer-events: none; }
.capacity { min-width: 4.75rem; padding-inline: 0.5rem; text-align: center; }
.section-title { width: min(100%, 35.5rem); margin-bottom: 1.25rem; font-size: 1.125rem; }
.cat-grid { display: grid; grid-template-columns: repeat(auto-fill, 6.75rem); gap: 1.5rem; align-items: stretch; }
.cat-grid > li { display: flex; min-width: 0; }
.cat-grid > li > * { width: 100%; }
.collection-status { padding-block: 0.75rem; font-size: 0.75rem; line-height: 1.6; }
.retry-button { margin-top: 0.5rem; color: var(--gold); text-decoration: underline; cursor: pointer; }
.cat-dialog { width: min(44rem, calc(100% - 2rem)); }
.cat-dialog form { display: flex; justify-content: end; margin-top: 1rem; }
@media (max-width: 1100px) {
  .collection { padding-inline: 0; }
  .collection-controls { grid-template-columns: minmax(0, 1fr) minmax(7rem, 0.6fr) auto; gap: 1rem; font-size: 0.875rem; }
}
@media (max-width: 640px) {
  .collection-controls { grid-template-columns: minmax(0, 1fr) auto; gap: 0.75rem; }
  .cat-search { grid-column: 1 / -1; }
  .cat-search input { font-size: 1rem; }
  .cat-search, .ownership-filter, .capacity { min-height: 2.75rem; }
  .ownership-filter select { min-height: 2.5rem; }
  .section-title { font-size: 1.125rem; }
  .cat-grid { grid-template-columns: repeat(auto-fill, minmax(8.25rem, 1fr)); gap: 1rem; }
  .collection-status { font-size: 0.875rem; }
}
</style>
