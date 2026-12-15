<script setup lang="ts">
import { heroArtwork } from '@/assets/heroes'

defineProps<{ name: string; imagePath: string }>()
</script>

<template>
  <div
    class="cat-portrait"
    :style="{ backgroundImage: heroArtwork[imagePath] ? `url(${heroArtwork[imagePath]!.background})` : undefined }"
  >
    <div class="portrait-oval" aria-hidden="true"></div>
    <img v-if="heroArtwork[imagePath]" :src="heroArtwork[imagePath]!.sprite" :alt="name" />
    <span v-else>{{ name }}</span>
  </div>
</template>

<style scoped>
.cat-portrait {
  position: relative;
  display: grid;
  aspect-ratio: 5 / 4;
  place-items: center;
  overflow: hidden;
  background-position: center bottom;
  background-size: cover;
  image-rendering: pixelated;
}

.portrait-oval {
  position: absolute;
  width: 68%;
  height: 94%;
  border-radius: 50%;
  background: #fff;
}

.cat-portrait img,
.cat-portrait span {
  position: relative;
  z-index: 1;
}

.cat-portrait img {
  width: 78%;
  height: 96%;
  min-height: 0;
  object-fit: contain;
}
</style>
