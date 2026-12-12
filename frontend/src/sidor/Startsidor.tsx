import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { statustext } from '../api/arenden'
import { ApiFel } from '../api/klient'
import { inkorg, type VerkstadRad } from '../api/personal'
import { useAuth } from '../auth/AuthContext'
import { SokArende } from '../komponenter/SokArende'

const datum = new Intl.DateTimeFormat('sv-SE', { day: 'numeric', month: 'short', year: 'numeric' })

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

/**
 * V-5 Inkorg (US-2.1, UC-2 steg 1): nya ärenden som väntar på att koordinatorn väljer verkstad, äldst först.
 * Kunden kan inte skicka kameran förrän verkstaden är vald, så det som ligger här håller kunden väntande.
 * Under listan finns sökningen, koordinatorns reserv när teknikern inte hinner ta emot ett paket (A-1).
 */
export function Inkorg() {
  const { loggaUt } = useAuth()
  const [rader, setRader] = useState<VerkstadRad[] | null>(null)
  const [fel, setFel] = useState<string | null>(null)

  useEffect(() => {
    let aktuell = true
    inkorg()
      .then((r) => aktuell && setRader(r))
      .catch((err) => {
        if (!aktuell) return
        if (err instanceof ApiFel && err.status === 401) loggaUt()
        else setFel('Inkorgen kunde inte hämtas. Försök igen om en stund.')
      })
    return () => {
      aktuell = false // sidan lämnades innan svaret kom
    }
  }, [loggaUt])

  return (
    <>
      <h1>Inkorg</h1>
      <h2>Väntar på verkstad{rader && rader.length > 0 && ` (${rader.length})`}</h2>
      <p className="liten">Kunden får adressen och kan skicka kameran först när du har valt verkstad. Äldst först.</p>

      {fel && <p className="fel" role="alert">{fel}</p>}
      {!fel && rader === null && <p className="liten">Hämtar inkorgen…</p>}
      {rader?.length === 0 && (
        <div className="lada tom">
          <p>Inga ärenden väntar på verkstad.</p>
        </div>
      )}
      {rader && rader.length > 0 && (
        <ul className="lista">
          {rader.map((r) => (
            <li key={r.id}>
              <Link className="lada rad" to={`/koordinator/arenden/${r.id}`}>
                <div>
                  <b>{r.modell}</b> · {r.serienummer}
                  <div className="liten">
                    <span className="nummer">{r.arendenummer}</span> · {r.kund} · anmäld {datum.format(new Date(r.skapad))}
                  </div>
                </div>
                <span className="status">{statustext[r.status]}</span>
              </Link>
            </li>
          ))}
        </ul>
      )}

      <h2>Ta emot ett paket</h2>
      <p className="liten">Om teknikern inte hinner kan du markera kameran mottagen själv.</p>
      <SokArende bas="/koordinator" />
    </>
  )
}
