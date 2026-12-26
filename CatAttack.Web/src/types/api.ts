export interface HealthResponse {
  status: string
  database: string
}

export interface AuthResponse {
  token: string
  user: PlayerProfile
}

export interface PlayerProfile {
  username: string
  needsStarter: boolean
}

export interface StarterCat {
  id: number
  name: string
  description: string
  imagePath: string
}

export interface OwnedCat {
  id: number
  name: string
  level: number
  imagePath: string
}

export interface CatCharacter {
  id: number
  ownedCatId: number | null
  name: string
  imagePath: string
  level: number | null
  description: string
  stats: {
    health: number
    attack: number
    defense: number
    speed: number
    energy: number
  }
}

export interface LeaderboardEntry {
  username: string
  wins: number
  losses: number
  experience: number
}
