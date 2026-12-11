import type { Roll } from '../api/klient'

/** Vart varje roll hamnar efter inloggning (US-4.1). */
export const startsida: Record<Roll, string> = {
  Kund: '/kund',
  Tekniker: '/tekniker',
  Koordinator: '/koordinator',
}
