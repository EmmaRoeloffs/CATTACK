import type { HealthResponse } from '@/types/api'

// The only place the API base URL is defined. Set VITE_API_BASE_URL at build/dev time.
const baseUrl = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5080'

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${baseUrl}${path}`, {
    ...init,
    headers: { Accept: 'application/json', ...init?.headers },
  })
  if (!response.ok) {
    throw new Error(`API ${response.status} ${response.statusText} for ${path}`)
  }
  return (await response.json()) as T
}

export const api = {
  getHealth: () => request<HealthResponse>('/api/health'),
}
