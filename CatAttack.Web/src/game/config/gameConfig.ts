import Phaser from 'phaser'
import { BattleScene } from '../scenes/BattleScene'

export function createGameConfig(parent: HTMLElement, soundMuted: boolean): Phaser.Types.Core.GameConfig {
  return {
    type: Phaser.AUTO,
    parent,
    width: 960,
    height: 540,
    backgroundColor: '#0f172a',
    callbacks: {
      postBoot: (game) => {
        game.sound.mute = soundMuted
      },
    },
    scale: {
      mode: Phaser.Scale.FIT,
      autoCenter: Phaser.Scale.CENTER_HORIZONTALLY,
    },
    scene: [BattleScene],
  }
}
