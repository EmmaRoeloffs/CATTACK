<script setup lang="ts">
import { computed } from 'vue'
import { newsUpdates, type NewsUpdate } from '@/content/news'
const props = withDefaults(defineProps<{ updates?: readonly NewsUpdate[] }>(), { updates: () => newsUpdates })
const sortedUpdates = computed(() => [...props.updates].sort((a, b) => Date.parse(b.publishedAt) - Date.parse(a.publishedAt)))
const dateFormat = new Intl.DateTimeFormat('en-US', {
  month: 'short', day: 'numeric', year: 'numeric', hour: '2-digit', minute: '2-digit', hourCycle: 'h23', timeZone: 'Europe/Amsterdam',
})
</script>
<template>
  <section id="news" class="news-feed" aria-labelledby="news-title">
    <h2 id="news-title" class="section-title">News &amp; Updates</h2>
    <div class="news-list">
      <article v-for="update in sortedUpdates" :id="`news-${update.id}`" :key="update.id" :aria-labelledby="`title-${update.id}`">
        <header>
          <h3 :id="`title-${update.id}`">{{ update.title }}</h3>
          <time :datetime="update.publishedAt" title="Europe/Amsterdam">{{ dateFormat.format(new Date(update.publishedAt)) }}</time>
        </header>
        <p v-for="(paragraph, index) in update.paragraphs" :key="index">{{ paragraph }}</p>
      </article>
      <p v-if="!sortedUpdates.length">More updates are on their way.</p>
    </div>
  </section>
</template>
<style scoped>
.news-feed { margin-top: 3rem; scroll-margin-top: 1.25rem; }
.news-list { display: grid; gap: 1.75rem; padding-top: 0.875rem; }
article + article { padding-top: 1.375rem; border-top: 0.0625rem solid var(--frame); }
h3 { color: var(--gold); font-size: 0.875rem; }
time { display: block; color: var(--gold); font-size: 0.5625rem; margin-top: 0.125rem; }
article p { margin-top: 0.8125rem; line-height: 1.5; }
</style>
