<script setup lang="ts">
import hero from '@artwork/Heros/Robin Cathood/Robin-cat-hero.png'
import attack from '@artwork/Icons/ATK-icon.png'
import coin from '@artwork/Icons/Coin-icon.png'
import heart from '@artwork/Icons/Health-icon.png'
const features = [
  { title: 'Choose your hero', description: 'Each hero has unique abilities and playstyles.', image: hero },
  { title: 'Master tactical combat', description: 'Use skills, manage energy and outsmart your opponents.', image: attack },
  { title: 'Build your collection', description: 'Discover new cats and try out different team combinations.', image: coin },
  { title: 'Grow stronger', description: 'Earn XP, level up and improve your hero!', image: heart },
]
</script>
<template>
  <ul class="feature-grid" role="list" aria-label="Your adventure">
    <li v-for="feature in features" :key="feature.title" class="feature-card">
      <img :src="feature.image" alt="" width="40" height="40" />
      <div><h2>{{ feature.title }}</h2><p>{{ feature.description }}</p></div>
    </li>
  </ul>
</template>
<style scoped>
.feature-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 0.875rem 0.8125rem; max-width: 26.125rem; }
.feature-card { display: grid; grid-template-columns: 2.75rem minmax(0, 1fr); align-items: center; gap: 0.625rem; padding: 0.375rem 0.6875rem; border: 0.0625rem solid var(--gold-border); }
img { width: 2.25rem; height: 2.375rem; object-fit: contain; image-rendering: pixelated; }
h2 { color: var(--gold); font-size: 0.6875rem; margin-bottom: 0.1875rem; }
p { font-size: 0.5625rem; line-height: 1.2; }
@media (max-width: 900px) { .feature-grid { grid-template-columns: 1fr; max-width: none; } .feature-card { min-height: 4rem; } h2 { font-size: 0.8125rem; } p { font-size: 0.6875rem; } }
</style>
