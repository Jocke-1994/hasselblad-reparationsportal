import { hamta } from './klient'

export type NyAnmalan = {
  modell: string
  serienummer: string
  felbeskrivning: string
  garanti: boolean
  inkopsdatum: string | null
}

export type AnmaltArende = { id: string; arendenummer: string; status: string; verkstad: string; adress: string }

/** US-1.1: skickar anmälan. Svaret har ärendenumret och adressen dit kameran ska. */
export function anmal(anmalan: NyAnmalan) {
  return hamta<AnmaltArende>('/api/arenden', { method: 'POST', body: JSON.stringify(anmalan) })
}
