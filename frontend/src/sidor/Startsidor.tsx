import { Link } from 'react-router'

/** Startsidorna per roll. Innehållet byggs i sina egna stories (US-1.2, US-3.1, US-2.1). */
export function MinaArenden() {
  return (
    <>
      <h1>Mina ärenden</h1>
      <Link className="knapp primar" to="/kund/ny">+ Ny anmälan</Link>
    </>
  )
}

export function VerkstadensArenden() {
  return <h1>Verkstadens ärenden</h1>
}

export function Inkorg() {
  return <h1>Inkorg</h1>
}
