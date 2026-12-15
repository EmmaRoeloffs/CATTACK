export interface HealthResponse {
  status: string
  database: string
}

export interface AuthResponse {
  token: string
}

export interface PlayerProfile {
  username: string
}

export interface LeaderboardEntry {
  username: string
  wins: number
  losses: number
  experience: number
}
