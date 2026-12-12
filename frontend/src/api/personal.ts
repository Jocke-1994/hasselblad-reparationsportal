import type { Handelse, Offert, Status } from './arenden'
import { hamta } from './klient'

/** En rad i tekniker- och koordinatorlistorna. Har kundens namn. */
export type VerkstadRad = { id: string; arendenummer: string; modell: string; serienummer: string; status: Status; skapad: string; kund: string }

/** Ärendet som tekniker och koordinator ser det: med kund och verkstad, inte kundens e-post. */
export type PersonalArende = {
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
  kund: string
  /** Null tills koordinatorn valt verkstad (US-2.2). */
  verkstad: string | null
  historik: Handelse[]
  /** US-3.2: statusarna teknikern kan välja härnäst. Tom när nästa steg är en egen åtgärd eller kundens. */
  nastaSteg: Status[]
  offert: Offert | null
}

export type Verkstad = { id: string; namn: string; arPartner: boolean }

/** US-2.2: verkstäderna koordinatorn kan välja mellan, Göteborg först. */
export function verkstader() {
  return hamta<Verkstad[]>('/api/verkstader')
}

/** US-2.2: väljer eller byter verkstad. Ger ApiFel 409 om kameran redan är mottagen, 400 om verkstaden saknas. */
export function valjVerkstad(id: string, verkstadId: string) {
  return hamta<PersonalArende>(`/api/arenden/${encodeURIComponent(id)}/verkstad`, {
    method: 'PUT',
    body: JSON.stringify({ verkstadId }),
  })
}

/** US-3.2: teknikern flyttar ärendet ett steg. Ger ApiFel 409 om steget inte går, 400 vid för lång kommentar. */
export function uppdateraStatus(id: string, status: Status, kommentar: string) {
  return hamta<PersonalArende>(`/api/arenden/${encodeURIComponent(id)}/status`, {
    method: 'POST',
    body: JSON.stringify({ status, kommentar }),
  })
}

export type NyOffert = {
  felorsak: string
  atgard: string
  beloppKr: number | null
  beraknadeDagar: number | null
  garanti: boolean
}

/** US-3.3: skickar felorsak och offert. Ger ApiFel 400 med fältfel, eller 409 om en offert redan finns. */
export function skickaOffert(id: string, offert: NyOffert) {
  return hamta<PersonalArende>(`/api/arenden/${encodeURIComponent(id)}/offert`, {
    method: 'POST',
    body: JSON.stringify(offert),
  })
}

/** US-2.1: koordinatorns inkorg, anmälda ärenden som väntar på verkstad, äldst först. */
export function inkorg() {
  return hamta<VerkstadRad[]>('/api/arenden/inkorg')
}

/** US-3.1: verkstadens ärenden som inte är avslutade, äldst först. */
export function verkstadensArenden() {
  return hamta<VerkstadRad[]>('/api/verkstad/arenden')
}

/** US-2.3: söker på ärendenumret från lappen. En tekniker får bara träffar på sin egen verkstad. */
export function sokArende(nummer: string) {
  return hamta<VerkstadRad[]>(`/api/verkstad/arenden?nummer=${encodeURIComponent(nummer.trim())}`)
}

export function hamtaPersonalArende(id: string) {
  return hamta<PersonalArende>(`/api/arenden/${encodeURIComponent(id)}`)
}

/** US-2.3: kameran har kommit fram. Ger ApiFel 409 om ärendet redan är mottaget. */
export function markeraMottagen(id: string) {
  return hamta<PersonalArende>(`/api/arenden/${encodeURIComponent(id)}/mottagen`, { method: 'POST' })
}

/** M-1 och M-2 i 06, räknade ur databasen (bara koordinatorn). */
export type Matvarden = {
  m1: { antal: number; medianArbetsdagar: number | null; malArbetsdagar: number }
  m2: { raknade: number; inomTid: number; andel: number | null; mal: number }
  beraknad: string
}

export function matvarden() {
  return hamta<Matvarden>('/api/matvarden')
}
