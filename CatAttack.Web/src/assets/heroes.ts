import robin from '@artwork/Heros/Robin Cathood/Robin-cat-hero.png'
import robinBackground from '@artwork/Heros/Robin Cathood/Robins-background.png'
import robinCard from '@artwork/Heros/Robin Cathood/Robin_Cat_Card.png'
import shotleg from '@artwork/Heros/Shotleg Leo/Shotleg-Cat_Hero.png'
import shotlegBackground from '@artwork/Heros/Shotleg Leo/Shotlegs_background.png'
import shotlegCard from '@artwork/Heros/Shotleg Leo/Shotleg_Cat_Card.png'
import purrtein from '@artwork/Heros/Purrtein Max/Purrtein_Cat_Hero.png'
import purrteinBackground from '@artwork/Heros/Purrtein Max/Purrteins_Background.png'
import purrteinCard from '@artwork/Heros/Purrtein Max/Purrtein_Cat_Card.png'

export const heroArtwork: Record<string, { sprite: string; background: string; card: string; tagline: string }> = {
  'Heros/Robin Cathood/Robin-cat-hero.png': { sprite: robin, background: robinBackground, card: robinCard, tagline: 'Swiftness and range' },
  'Heros/Shotleg Leo/Shotleg-Cat_Hero.png': { sprite: shotleg, background: shotlegBackground, card: shotlegCard, tagline: 'A little extra protection' },
  'Heros/Purrtein Max/Purrtein_Cat_Hero.png': { sprite: purrtein, background: purrteinBackground, card: purrteinCard, tagline: 'Look out! Here he comes.' },
}
