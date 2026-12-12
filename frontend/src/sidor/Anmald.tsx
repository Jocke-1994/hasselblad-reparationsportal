import { Link, Navigate, useLocation } from 'react-router'
import type { AnmaltArende } from '../api/arenden'

/**
 * Kvitto efter anmälan (US-1.1, UC-1 steg 6): ärendenumret. Adressen finns inte än, eftersom koordinatorn
 * väljer verkstad först (svaret 2026-12-11). Den visas sedan på ärendets sida (V-4, US-1.3).
 */
export function Anmald() {
  const arende = useLocation().state as AnmaltArende | null
  if (!arende) return <Navigate to="/kund" replace />

  return (
    <section className="lada">
      <h1>Anmälan är skickad</h1>
      <p>
        Ditt ärendenummer är <b className="nummer">{arende.arendenummer}</b>. Status: Anmäld.
      </p>
      <p>
        <b>Vänta med att skicka kameran.</b> Vi väljer vilken verkstad som ska laga den, och då visas adressen
        på ärendets sida.
      </p>
      <p>
        När du skickar: skriv ärendenumret <b>{arende.arendenummer}</b> på en lapp och lägg den i paketet. Då vet
        verkstaden vems kamera det är.
      </p>
      <div className="knappar">
        <Link to={`/kund/arenden/${arende.id}`}>Öppna ärendet</Link>
        <Link to="/kund">Till Mina ärenden</Link>
        <Link to="/kund/ny">Anmäl en kamera till</Link>
      </div>
    </section>
  )
}
