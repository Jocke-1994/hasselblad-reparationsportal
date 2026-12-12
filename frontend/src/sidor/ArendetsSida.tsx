import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router'
import { hamtaArende, statustext, type KundArende } from '../api/arenden'
import { ApiFel } from '../api/klient'
import { OffertVisning } from '../komponenter/OffertVisning'
import { useAuth } from '../auth/AuthContext'

const dag = new Intl.DateTimeFormat('sv-SE', { day: 'numeric', month: 'short', year: 'numeric' })
const dagOchTid = new Intl.DateTimeFormat('sv-SE', { day: 'numeric', month: 'short', hour: '2-digit', minute: '2-digit' })

type Lage = { typ: 'hamtar' } | { typ: 'klar'; arende: KundArende } | { typ: 'saknas' } | { typ: 'fel' }

/** V-4 Ärendet (US-1.3, UC-5). Offert och klart-datum läggs till i US-1.4 och US-1.5. */
export function ArendetsSida() {
  const { id = '' } = useParams()
  const { loggaUt } = useAuth()
  const [lage, setLage] = useState<Lage>({ typ: 'hamtar' })

  const hamta = useCallback(() => {
    let aktuell = true
    hamtaArende(id)
      .then((arende) => aktuell && setLage({ typ: 'klar', arende }))
      .catch((err) => {
        if (!aktuell) return
        if (err instanceof ApiFel && err.status === 401) loggaUt()
        else if (err instanceof ApiFel && err.status === 404) setLage({ typ: 'saknas' })
        else setLage({ typ: 'fel' })
      })
    return () => {
      aktuell = false
    }
  }, [id, loggaUt])

  useEffect(hamta, [hamta])

  function forsokIgen() {
    setLage({ typ: 'hamtar' })
    hamta()
  }

  return (
    <section>
      <Link to="/kund">← Mina ärenden</Link>
      {lage.typ === 'hamtar' && <p className="liten">Hämtar ärendet…</p>}
      {lage.typ === 'saknas' && (
        <div className="lada">
          <h1>Ärendet finns inte</h1>
          <p>Kontrollera länken, eller gå tillbaka till dina ärenden.</p>
        </div>
      )}
      {lage.typ === 'fel' && (
        <div className="lada">
          <p className="fel" role="alert">Ärendet kunde inte hämtas.</p>
          <button className="primar" onClick={forsokIgen}>Försök igen</button>
        </div>
      )}
      {lage.typ === 'klar' && <Arendet a={lage.arende} />}
    </section>
  )
}

function Arendet({ a }: { a: KundArende }) {
  return (
    <>
      <div className="rubrikrad">
        <h1>
          {a.modell} · {a.serienummer}
        </h1>
        <span className="status stor">{statustext[a.status]}</span>
      </div>

      <div className="lada">
        <p className="liten">
          <span className="nummer">{a.arendenummer}</span> · anmäld {dag.format(new Date(a.skapad))}
          {a.garanti && a.inkopsdatum && <> · garanti, köpt {dag.format(new Date(a.inkopsdatum))}</>}
        </p>
        <p>
          <b>Ditt fel:</b> {a.felbeskrivning}
        </p>
        {a.felorsak && (
          <p>
            <b>Teknikerns felorsak:</b> {a.felorsak}
          </p>
        )}
        {a.skickaTill && (
          <div className="skicka">
            Skicka kameran till: <b>{a.skickaTill}</b>
            <br />
            Skriv ärendenumret <b className="nummer">{a.arendenummer}</b> på en lapp i paketet.
          </div>
        )}
        {a.status === 'Anmald' && !a.skickaTill && (
          <div className="skicka">
            Vänta med att skicka kameran. Vi väljer vilken verkstad som ska laga den, och då visas adressen här.
          </div>
        )}
      </div>

      {a.offert && <OffertVisning offert={a.offert} />}

      <h2>Historik</h2>
      <ol className="historik">
        {a.historik.map((h, i) => (
          <li key={i}>
            <b>{statustext[h.status]}</b> <span className="liten">{dagOchTid.format(new Date(h.tid))}</span>
            {h.kommentar && <div>{h.kommentar}</div>}
          </li>
        ))}
      </ol>
    </>
  )
}
