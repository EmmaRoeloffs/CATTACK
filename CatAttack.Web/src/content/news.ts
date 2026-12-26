export interface NewsUpdate {
  id: string
  title: string
  publishedAt: string
  paragraphs: string[]
}

// Add entries here. The feed orders them newest first and renders text safely.
// Include a timezone in each ISO date so publication times are unambiguous.
export const newsUpdates: NewsUpdate[] = [
  {
    id: 'active-development',
    title: 'CATTACK is now in active development!',
    publishedAt: '2026-12-18T15:14:00+01:00',
    paragraphs: ['Your adventure will begin soon. Official release date is yet to be confirmed.'],
  },
]
