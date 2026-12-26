import assert from 'node:assert/strict'
import { test } from 'node:test'
import { collectionKey, filterCollection } from '../src/services/collection.ts'

const cats = [
  { id: 1002, ownedCatId: null, level: null, name: 'Shotleg Leo' },
  { id: 1001, ownedCatId: 42, level: 2, name: 'Robin Cathood' },
  { id: 1001, ownedCatId: 41, level: 1, name: 'Robin Cathood' },
]

test('duplicate owned heroes keep separate identities and cards', () => {
  const owned = filterCollection(cats, '', 'owned')
  assert.equal(owned.length, 2)
  assert.equal(new Set(owned.map(collectionKey)).size, 2)
  assert.deepEqual(owned.map(cat => cat.ownedCatId), [41, 42])
})

test('search ignores case and surrounding whitespace, within the selected ownership', () => {
  assert.equal(filterCollection(cats, '  ROBIN  ', 'owned').length, 2)
  assert.equal(filterCollection(cats, 'robin', 'unowned').length, 0)
})

test('locked names stay hidden from search', () => {
  assert.equal(filterCollection(cats, 'shotleg', 'all').length, 0)
  assert.equal(filterCollection(cats, '???', 'unowned').length, 1)
})

test('owned heroes precede locked entries without changing the source collection', () => {
  const result = filterCollection(cats, '', 'all')
  assert.deepEqual(result.map(collectionKey), ['cat-41', 'cat-42', 'type-1002'])
  assert.equal(cats[0].id, 1002)
})

test('empty catalogs and no matches produce empty lists', () => {
  assert.deepEqual(filterCollection([], '', 'all'), [])
  assert.deepEqual(filterCollection(cats, 'no such cat', 'all'), [])
})
