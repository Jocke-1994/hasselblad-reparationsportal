import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { minaArenden, statustext, type ArendeRad } from '../api/arenden'
import { ApiFel } from '../api/klient'
import { useAuth } from '../auth/AuthContext'

const datum = new Intl.DateTimeFormat('sv-SE', { day: 'numeric', month: 'short', year: 'numeric' })

/** V-2 Mina ärenden (US-1.2, UC-5). Kundens startsida. */
export function MinaArenden() {
  const { loggaUt } = useAuth()
  const [rader, setRader] = useState<ArendeRad[] | null>(null)
  const [fel, setFel] = useState<string | null>(null)

  useEffect(() => {
    let aktuell = true
    minaArenden()
      .then((r) => aktuell && setRader(r))
      .catch((err) => {
        if (!aktuell) return
        if (err instanceof ApiFel && err.status === 401) loggaUt()
        else setFel('Ärendena kunde inte hämtas. Försök igen om en stund.')
      })
    return () => {
      aktuell = false // sidan lämnades innan svaret kom
    }
  }, [loggaUt])

  return (
    <section>
      <div className="rubrikrad">
        <h1>Mina ärenden</h1>
        <Link className="knapp primar" to="/kund/ny">+ Ny anmälan</Link>
      </div>

      {fel && <p className="fel" role="alert">{fel}</p>}
      {!fel && rader === null && <p className="liten">Hämtar dina ärenden…</p>}

      {rader?.length === 0 && (
        <div className="lada tom">
          <p>Du har inga ärenden än.</p>
          <Link to="/kund/ny">Anmäl en kamera för reparation</Link>
        </div>
      )}

      {rader && rader.length > 0 && (
        <ul className="lista">
          {rader.map((r) => (
            <li key={r.id}>
              <Link className="lada rad" to={`/kund/arenden/${r.id}`}>
                <div>
                  <b>{r.modell}</b> · {r.serienummer}
                  <div className="liten">
                    <span className="nummer">{r.arendenummer}</span> · anmäld {datum.format(new Date(r.skapad))}
                  </div>
                </div>
                <span className="status">{statustext[r.status]}</span>
              </Link>
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
