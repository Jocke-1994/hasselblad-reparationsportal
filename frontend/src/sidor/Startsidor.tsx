import { SokArende } from '../komponenter/SokArende'

/** V-7 Verkstadens ärenden. Sökningen hör till US-2.3, listan med alla verkstadens ärenden kommer i US-3.1. */
export function VerkstadensArenden() {
  return (
    <>
      <h1>Verkstadens ärenden</h1>
      <h2>Har ett paket kommit?</h2>
      <SokArende bas="/tekniker" />
    </>
  )
}

/** V-5 Inkorg. Själva inkorgen kommer i US-2.1. Sökningen är koordinatorns reserv när teknikern inte hinner (A-1). */
export function Inkorg() {
  return (
    <>
      <h1>Inkorg</h1>
      <h2>Ta emot ett paket</h2>
      <p className="liten">Om teknikern inte hinner kan du markera kameran mottagen själv.</p>
      <SokArende bas="/koordinator" />
    </>
  )
}
