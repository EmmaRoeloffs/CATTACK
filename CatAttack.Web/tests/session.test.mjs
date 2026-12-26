import assert from 'node:assert/strict'
import { beforeEach, test } from 'node:test'
import { getStoredToken, storeToken } from '../src/services/session.ts'

function storage() {
  const values = new Map()
  return {
    getItem: key => values.get(key) ?? null,
    setItem: (key, value) => values.set(key, value),
    removeItem: key => values.delete(key),
  }
}

beforeEach(() => {
  Object.defineProperty(globalThis, 'localStorage', { value: storage(), configurable: true })
  Object.defineProperty(globalThis, 'sessionStorage', { value: storage(), configurable: true })
})

test('ordinary login stays in the current tab', () => {
  storeToken('tab-token')
  assert.equal(getStoredToken(), 'tab-token')
  assert.equal(localStorage.getItem('catattack.token'), null)
  assert.equal(sessionStorage.getItem('catattack.token'), 'tab-token')
})

test('remembered login replaces a previous tab session', () => {
  storeToken('old-tab-token')
  storeToken('remembered-token', true)
  assert.equal(getStoredToken(), 'remembered-token')
  assert.equal(localStorage.getItem('catattack.token'), 'remembered-token')
  assert.equal(sessionStorage.getItem('catattack.token'), null)
})

test('turning off remember removes the previous persistent token', () => {
  storeToken('old-persistent-token', true)
  storeToken('new-tab-token', false)
  assert.equal(getStoredToken(), 'new-tab-token')
  assert.equal(localStorage.getItem('catattack.token'), null)
})

test('logout clears both storage locations, including a stale token', () => {
  localStorage.setItem('catattack.token', 'persistent-token')
  sessionStorage.setItem('catattack.token', 'stale-tab-token')
  storeToken(null)
  assert.equal(getStoredToken(), null)
  assert.equal(localStorage.getItem('catattack.token'), null)
  assert.equal(sessionStorage.getItem('catattack.token'), null)
})
