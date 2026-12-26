<script setup lang="ts">
import { onBeforeUnmount, ref } from 'vue'
// CATAAS serves images directly, without an API key.
const imageUrl = ref('')
const loading = ref(false)
const failed = ref(false)
let timeout: ReturnType<typeof setTimeout>
function finish(error = false) {
  clearTimeout(timeout)
  loading.value = false
  failed.value = error
}
function refresh() {
  clearTimeout(timeout)
  loading.value = true
  failed.value = false
  imageUrl.value = `https://cataas.com/cat?width=360&height=320&fit=cover&fresh=${Date.now()}`
  timeout = setTimeout(() => finish(true), 12000)
}
refresh()
onBeforeUnmount(() => clearTimeout(timeout))
</script>
<template>
  <button class="random-cat" type="button" aria-label="Show another random cat" :aria-busy="loading" :disabled="loading" title="Click for another cat · Photos by CATAAS" @click="refresh">
    <span class="cat-photo">
      <img v-if="!failed" v-show="!loading" :key="imageUrl" :src="imageUrl" alt="A random cat from CATAAS" width="90" height="76" referrerpolicy="no-referrer" @load="finish()" @error="finish(true)" />
      <span v-if="loading" role="status">Finding a cat…</span>
      <span v-else-if="failed" role="status">Cat wandered off.<br />Click to retry.</span>
    </span>
    <span class="cat-caption">Random cat!</span>
  </button>
</template>
<style scoped>
.random-cat { display: grid; gap: 0.25rem; width: 6.75rem; padding: 0.5625rem 0.625rem 0.4375rem; background: #090a0d; font-size: 0.625rem; font-weight: 700; cursor: pointer; }
.cat-photo { display: grid; width: 100%; height: 4.75rem; place-items: center; text-align: center; font-size: 0.5625rem; font-weight: 400; }
.cat-photo img { width: 100%; height: 100%; object-fit: cover; image-rendering: auto; }
.cat-caption { line-height: 1; }
.random-cat:disabled { cursor: wait; }
</style>
