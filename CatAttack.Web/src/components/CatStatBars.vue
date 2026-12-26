<script setup lang="ts">
import type { CatCharacter } from '@/types/api'
import health from '@artwork/Icons/Health-icon.png'
import attack from '@artwork/Icons/ATK-icon.png'
import defense from '@artwork/Icons/DEF-icon.png'
import speed from '@artwork/Icons/Speed-icon.png'

defineProps<{ stats: CatCharacter['stats']; unknown?: boolean }>()

// Visual reference ranges, not gameplay caps. Upgraded values remain available
// to assistive technology and in the cat details, even above these ranges.
const definitions = [
  { key: 'health', label: 'Health', icon: health, color: '#d84855', reference: 200 },
  { key: 'attack', label: 'Attack', icon: attack, color: '#efb32b', reference: 24 },
  { key: 'defense', label: 'Defense', icon: defense, color: '#159cde', reference: 16 },
  { key: 'speed', label: 'Speed', icon: speed, color: '#439e30', reference: 20 },
] as const
</script>

<template>
  <dl class="stat-bars">
    <div v-for="stat in definitions" :key="stat.key" class="stat-row" :style="{ '--stat-color': stat.color }">
      <dt><img :src="stat.icon" alt="" width="16" height="16" /><span>{{ stat.label }}</span></dt>
      <dd>
        <span v-if="unknown" class="empty-bar" :aria-label="`${stat.label}: unknown`"></span>
        <meter v-else min="0" :max="Math.max(stat.reference, stats[stat.key])" :value="Math.max(0, stats[stat.key])" :aria-label="`${stat.label}: ${stats[stat.key]}`" :title="`${stat.label}: ${stats[stat.key]}`">{{ stats[stat.key] }}</meter>
      </dd>
    </div>
  </dl>
</template>

<style scoped>
.stat-bars { display: grid; gap: 0.3125rem; }
.stat-row { display: grid; grid-template-columns: max(2.5rem, 50px) minmax(0, 1fr); align-items: center; gap: 0.25rem; }
dt { display: flex; align-items: center; gap: 0.25rem; font-size: max(0.375rem, 10px); color: #e2e0df; }
dt img { width: max(0.5rem, 10px); height: max(0.5rem, 10px); object-fit: contain; image-rendering: pixelated; }
dd { min-width: 0; }
meter, .empty-bar { display: block; width: 100%; height: max(0.375rem, 7px); }
meter { appearance: none; background: #282727; border: 1px solid #625748; }
.empty-bar { background: #282727; border: 1px solid #625748; }
meter::-webkit-meter-bar { height: 100%; border: 0; border-radius: 0; background: #282727; }
meter::-webkit-meter-optimum-value { background: var(--stat-color); }
meter::-moz-meter-bar { background: var(--stat-color); }
@media (max-width: 640px) {
  .stat-row { grid-template-columns: 3.5rem minmax(0, 1fr); }
  dt { font-size: 0.625rem; }
  dt img { width: 0.625rem; height: 0.625rem; }
  meter, .empty-bar { height: 0.4375rem; }
}
</style>
