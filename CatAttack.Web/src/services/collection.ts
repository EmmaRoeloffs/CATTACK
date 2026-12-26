import type { CatCharacter } from '../types/api'

export type OwnershipFilter = 'all' | 'owned' | 'unowned'
export const collectionCapacity = 24

export function collectionKey(cat: CatCharacter): string {
  return cat.level === null ? `type-${cat.id}` : `cat-${cat.ownedCatId ?? cat.id}`
}

export function filterCollection(cats: readonly CatCharacter[], search: string, ownership: OwnershipFilter): CatCharacter[] {
  const query = search.trim().toLocaleLowerCase()
  return cats
    .filter(cat => ownership === 'all' || (ownership === 'owned' ? cat.level !== null : cat.level === null))
    // Locked heroes stay mysterious, including when searching.
    .filter(cat => (cat.level === null ? '??? unknown unowned' : cat.name).toLocaleLowerCase().includes(query))
    .sort((a, b) => Number(b.level !== null) - Number(a.level !== null) || a.id - b.id || (a.ownedCatId ?? 0) - (b.ownedCatId ?? 0))
}
