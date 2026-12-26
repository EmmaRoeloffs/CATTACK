import type { AuthResponse, CatCharacter, HealthResponse, LeaderboardEntry, OwnedCat, PlayerProfile, StarterCat } from '@/types/api'

// The only place the API base URL is defined. Set VITE_API_BASE_URL at build/dev time.
const baseUrl = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5080'

export class ApiError extends Error {
  constructor(public readonly status: number, message: string) {
    super(message)
  }
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${baseUrl}${path}`, {
    ...init,
    headers: { Accept: 'application/json', ...init?.headers },
  })
  if (!response.ok) {
    throw new ApiError(response.status, `API ${response.status} ${response.statusText} for ${path}`)
  }
  return (await response.json()) as T
}

export const api = {
  getHealth: () => request<HealthResponse>('/api/health'),
  getLeaderboard: () => request<LeaderboardEntry[]>('/api/leaderboard'),
  getCurrentPlayer: (token: string) =>
    request<PlayerProfile>('/api/auth/me', { headers: { Authorization: `Bearer ${token}` } }),
  getStarterCats: (token: string) =>
    request<StarterCat[]>('/api/cats/starters', { headers: { Authorization: `Bearer ${token}` } }),
  getCollection: (token: string) =>
    request<OwnedCat[]>('/api/cats', { headers: { Authorization: `Bearer ${token}` } }),
  getCatCatalog: (token: string) =>
    request<CatCharacter[]>('/api/cats/catalog', { headers: { Authorization: `Bearer ${token}` } }),
  chooseStarter: (token: string, catTypeId: number) =>
    request<OwnedCat>('/api/cats/starter', {
      method: 'POST',
      headers: { Authorization: `Bearer ${token}`, 'Content-Type': 'application/json' },
      body: JSON.stringify({ catTypeId }),
    }),
  register: (username: string, email: string, password: string) =>
    request<AuthResponse>('/api/auth/register', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ username, email, password }),
    }),
  login: (username: string, password: string) =>
    request<AuthResponse>('/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ username, password }),
    }),
}
