<script setup lang="ts">
import { computed } from 'vue'
import CatPortrait from '@/components/CatPortrait.vue'
import type { CatCharacter } from '@/types/api'
import health from '@artwork/Skills/Health-icon.png'
import attack from '@artwork/Skills/ATK-icon.png'
import defense from '@artwork/Skills/DEF-icon.png'
import speed from '@artwork/Skills/Speed-icon.png'
import energy from '@artwork/Skills/Mana-icon.png'

const props = defineProps<{ cat: CatCharacter }>()
const stats = computed(() => [
  { label: 'HEALTH', value: props.cat.stats.health, icon: health, color: '#d84855' },
  { label: 'ATTACK', value: props.cat.stats.attack, icon: attack, color: '#efb32b' },
  { label: 'DEFENSE', value: props.cat.stats.defense, icon: defense, color: '#159cde' },
  { label: 'SPEED', value: props.cat.stats.speed, icon: speed, color: '#439e30' },
  { label: 'ENERGY', value: props.cat.stats.energy, icon: energy, color: '#9836cd' },
])
</script>

<template>
  <aside class="cat-details" aria-labelledby="selected-cat-name">
    <div class="cat-summary">
      <h2 id="selected-cat-name">{{ cat.name }}</h2>
      <CatPortrait :name="cat.name" :image-path="cat.imagePath" />
      <div class="detail-copy">
        <p class="ownership">{{ cat.level === null ? 'Unowned · Base stats' : `Lv. ${cat.level}` }}</p>
        <p class="cat-intro">{{ cat.description }}</p>
      </div>
    </div>
    <dl class="cat-stats">
      <div v-for="stat in stats" :key="stat.label" class="stat-row">
        <dt>
          <span class="stat-icon" :style="{ borderColor: stat.color }"><img :src="stat.icon" alt="" width="32" height="32" /></span>
          <span class="stat-label">{{ stat.label }}</span>
        </dt>
        <dd>{{ stat.value }}</dd>
      </div>
    </dl>
  </aside>
</template>

<style scoped>
.cat-details {
  display: grid;
  grid-template-columns: minmax(0, 1.1fr) minmax(0, 1fr);
  gap: clamp(12px, 1cqw, 20px);
  overflow: hidden;
  align-self: start;
  border: 1px solid var(--game-border);
  border-radius: 6px;
  background: #29231d;
  padding: clamp(14px, 1.1cqw, 20px);
}

.cat-summary {
  min-width: 0;
}

h2 {
  margin-bottom: 10px;
  font-size: clamp(18px, 1.3cqw, 24px);
  line-height: 1.3;
  text-align: center;
}

.cat-details :deep(.cat-portrait) {
  height: 170px;
  aspect-ratio: auto;
  border-radius: 3px;
}

.cat-details :deep(.portrait-oval) {
  width: auto;
  aspect-ratio: 0.9;
}

.detail-copy {
  padding-top: 12px;
  font-size: 13px;
}

.ownership {
  margin-bottom: 5px;
  color: #d0d0dd;
  text-align: center;
}

.cat-intro {
  line-height: 1.5;
}

.cat-stats {
  display: grid;
  align-content: start;
  gap: 8px;
}

.stat-row {
  display: grid;
  grid-template-columns: 50px minmax(0, 1fr);
  grid-template-rows: auto auto;
  align-items: center;
  column-gap: 12px;
  min-height: 58px;
  padding-right: 8px;
  border: 1px solid #44372c;
  border-radius: 3px;
  background: #1b1815;
}

dt {
  display: contents;
}

.stat-icon {
  display: grid;
  place-items: center;
  grid-column: 1;
  grid-row: 1 / 3;
  align-self: stretch;
  border: 1px solid;
  border-radius: 3px;
  background: #302922;
}

.stat-label {
  grid-column: 2;
  grid-row: 1;
  align-self: end;
  padding-top: 6px;
  color: #e2d9ce;
  font-size: 11px;
}

dt img {
  width: 32px;
  height: 32px;
  object-fit: contain;
}

dd {
  grid-column: 2;
  grid-row: 2;
  align-self: start;
  padding-bottom: 6px;
  font-size: 23px;
  line-height: 1.2;
  text-align: left;
}

@media (max-width: 640px) {
  .cat-details {
    gap: 12px;
    padding: 12px;
  }

  h2 {
    font-size: 16px;
  }

  .cat-details :deep(.cat-portrait) {
    height: 130px;
  }

  .stat-row {
    grid-template-columns: 40px minmax(0, 1fr);
    column-gap: 6px;
  }

  .stat-icon img {
    width: 28px;
    height: 28px;
  }

  .stat-label {
    font-size: 10px;
  }
}
</style>
