import Phaser from 'phaser'

// Presentation only: battle outcomes are decided by the API, this scene just renders them.
export class BattleScene extends Phaser.Scene {
  constructor() {
    super('BattleScene')
  }

  create() {
    const { width, height } = this.scale
    this.add
      .text(width / 2, height / 2, 'Cat Attack - Battle Scene', {
        fontFamily: 'sans-serif',
        fontSize: '32px',
        color: '#fbbf24',
      })
      .setOrigin(0.5)
  }
}
