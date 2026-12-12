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

export type Handelse = { status: Status; kommentar: string; tid: string }

/** US-3.3: teknikerns offert. Kunden svarar på den i US-1.4. */
export type Offert = {
  atgard: string
  beloppKr: number
  beraknadeDagar: number
  garanti: boolean
  skickad: string
  svar: 'Obesvarad' | 'Godkand' | 'Nekad'
  besvarad: string | null
}

export type KundArende = {
  id: string
  arendenummer: string
  modell: string
  serienummer: string
  felbeskrivning: string
  garanti: boolean
  inkopsdatum: string | null
  status: Status
  skapad: string
  felorsak: string | null
  /** Adressen att skicka kameran till. Finns när koordinatorn valt verkstad, och bara medan ärendet är Anmält. */
  skickaTill: string | null
  /** Nyaste först. */
  historik: Handelse[]
  offert: Offert | null
}

/** US-1.3: ett av kundens ärenden. Ger ApiFel 404 om det inte finns eller är någon annans. */
export function hamtaArende(id: string) {
  return hamta<KundArende>(`/api/arenden/${encodeURIComponent(id)}`)
}

/** US-1.4: kunden godkänner eller nekar offerten. Ger ApiFel 409 om den redan är besvarad. */
export function svaraPaOffert(id: string, godkann: boolean) {
  return hamta<KundArende>(`/api/arenden/${encodeURIComponent(id)}/offert/svar`, {
    method: 'POST',
    body: JSON.stringify({ godkann }),
  })
}

export type AnmaltArende = { id: string; arendenummer: string; status: string }

/** US-1.1: skickar anmälan. Svaret har ärendenumret. Adressen kommer när koordinatorn valt verkstad. */
export function anmal(anmalan: NyAnmalan) {
  return hamta<AnmaltArende>('/api/arenden', { method: 'POST', body: JSON.stringify(anmalan) })
}
