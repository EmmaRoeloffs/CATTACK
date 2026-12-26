<script setup lang="ts">
import FeatureGrid from '@/components/home/FeatureGrid.vue'
import NewsFeed from '@/components/home/NewsFeed.vue'
</script>
<template>
  <div class="home-content">
    <section aria-labelledby="welcome-title">
      <h1 id="welcome-title" class="section-title">A world of adventure awaits</h1>
      <p class="welcome-copy">CATTACK is an interactive 2D web game with RPG elements. Choose your Starter Cat, train them through battles, earn XP, level up, and collect more Hero Cats!</p>
      <FeatureGrid />
    </section>
    <NewsFeed />
  </div>
</template>
<style scoped>
.home-content { margin-top: -0.5rem; padding-right: 4.875rem; }
.welcome-copy { margin-block: 0.875rem 1.5625rem; line-height: 1.25; }
@media (max-width: 1100px) { .home-content { padding-right: 0; } }
@media (max-width: 640px) { .home-content { margin-top: 0; } }
</style>
