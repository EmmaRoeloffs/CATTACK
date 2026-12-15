import Phaser from 'phaser'
import { createGameConfig } from './config/gameConfig'

// Single app-wide instance: starting again (remount, HMR) always destroys the previous game first.
let game: Phaser.Game | null = null

export function startGame(parent: HTMLElement, soundMuted = false): Phaser.Game {
  destroyGame()
  game = new Phaser.Game(createGameConfig(parent, soundMuted))
  return game
}

export function destroyGame(): void {
  game?.destroy(true)
  game = null
}
