import { hamta } from './klient'

export type NyAnmalan = {
  modell: string
  serienummer: string
  felbeskrivning: string
  garanti: boolean
  inkopsdatum: string | null
}

/** Statusarna som API:t skickar (enum-namnen i domänen). */
export type Status = 'Anmald' | 'Mottagen' | 'Felsokning' | 'OffertSkickad' | 'UnderReparation' | 'KlarForRetur' | 'Avslutad'

/** Texten kunden ser. Ligger i frontend, eftersom det är UI-text. */
export const statustext: Record<Status, string> = {
  Anmald: 'Anmäld',
  Mottagen: 'Mottagen',
  Felsokning: 'Felsökning',
  OffertSkickad: 'Offert skickad',
  UnderReparation: 'Under reparation',
  KlarForRetur: 'Klar för retur',
  Avslutad: 'Avslutad',
}

export type ArendeRad = { id: string; arendenummer: string; modell: string; serienummer: string; status: Status; skapad: string }

/** US-1.2: den inloggade kundens ärenden, nyaste först. */
export function minaArenden() {
  return hamta<ArendeRad[]>('/api/arenden/mina')
}

export type AnmaltArende = { id: string; arendenummer: string; status: string; verkstad: string; adress: string }

/** US-1.1: skickar anmälan. Svaret har ärendenumret och adressen dit kameran ska. */
export function anmal(anmalan: NyAnmalan) {
  return hamta<AnmaltArende>('/api/arenden', { method: 'POST', body: JSON.stringify(anmalan) })
}
