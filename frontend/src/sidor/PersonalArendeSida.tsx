import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router'
import { statustext } from '../api/arenden'
import { ApiFel } from '../api/klient'
import { hamtaPersonalArende, markeraMottagen, type PersonalArende } from '../api/personal'
import { useAuth } from '../auth/AuthContext'
import { OffertVisning } from '../komponenter/OffertVisning'
import { SkrivOffert } from '../komponenter/SkrivOffert'
import { UppdateraStatus } from '../komponenter/UppdateraStatus'
import { ValjVerkstad } from '../komponenter/ValjVerkstad'

const dag = new Intl.DateTimeFormat('sv-SE', { day: 'numeric', month: 'short', year: 'numeric' })
const dagOchTid = new Intl.DateTimeFormat('sv-SE', { day: 'numeric', month: 'short', hour: '2-digit', minute: '2-digit' })

type Lage = { typ: 'hamtar' } | { typ: 'klar'; arende: PersonalArende } | { typ: 'saknas' } | { typ: 'fel' }

/**
 * V-8 Ärendet för tekniker och koordinator (US-2.3), med koordinatorns val av verkstad (V-6, US-2.2).
 * Teknikern flyttar ärendet vidare med status och kommentar (US-3.2) och skriver offerten (US-3.3).
 */
export function PersonalArendeSida({ bas }: { bas: '/tekniker' | '/koordinator' }) {
  const { id = '' } = useParams()
  const { loggaUt } = useAuth()
  const [lage, setLage] = useState<Lage>({ typ: 'hamtar' })
  const [markerar, setMarkerar] = useState(false)
  const [meddelande, setMeddelande] = useState<string | null>(null)
  const [klart, setKlart] = useState<string | null>(null)

  const hamta = useCallback(() => {
    let aktuell = true
    hamtaPersonalArende(id)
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

  /** Någon annan hann före (409). Visa det och hämta ärendet som det är nu. */
  function hannFore(text: string) {
    setKlart(null)
    setMeddelande(text)
    hamta()
  }

  function statusSparad(arende: PersonalArende) {
    setMeddelande(null)
    setLage({ typ: 'klar', arende })
    setKlart(`Sparat. Kunden ser nu status ${statustext[arende.status]}.`)
  }

  function offertSkickad(arende: PersonalArende) {
    setMeddelande(null)
    setLage({ typ: 'klar', arende })
    setKlart('Offerten är skickad. Kunden kan nu godkänna eller neka den.')
  }

  function verkstadSparad(arende: PersonalArende) {
    setMeddelande(null)
    setLage({ typ: 'klar', arende })
    setKlart(`Sparat. Kunden ser nu adressen till ${arende.verkstad}.`)
  }

  async function mottagen() {
    setKlart(null)
    setMeddelande(null)
    setMarkerar(true)
    try {
      setLage({ typ: 'klar', arende: await markeraMottagen(id) })
    } catch (err) {
      if (err instanceof ApiFel && err.status === 401) loggaUt()
      else if (err instanceof ApiFel && err.status === 409) hannFore(err.message)
      else setMeddelande('Det gick inte att spara. Försök igen.')
    } finally {
      setMarkerar(false)
    }
  }

  const tillbaka = <Link to={bas}>← {bas === '/tekniker' ? 'Verkstadens ärenden' : 'Inkorg'}</Link>

  if (lage.typ === 'hamtar') return <section>{tillbaka}<p className="liten">Hämtar ärendet…</p></section>
  if (lage.typ === 'saknas')
    return (
      <section>
        {tillbaka}
        <div className="lada"><h1>Ärendet finns inte</h1><p>Det finns inget sådant ärende som du kan se.</p></div>
      </section>
    )
  if (lage.typ === 'fel')
    return (
      <section>
        {tillbaka}
        <div className="lada">
          <p className="fel" role="alert">Ärendet kunde inte hämtas.</p>
          <button className="primar" onClick={() => { setLage({ typ: 'hamtar' }); hamta() }}>Försök igen</button>
        </div>
      </section>
    )

  const a = lage.arende
  return (
    <section>
      {tillbaka}
      <div className="rubrikrad">
        <h1><span className="nummer">{a.arendenummer}</span> · {a.modell}</h1>
        <span className="status stor">{statustext[a.status]}</span>
      </div>

      <div className="lada">
        <dl className="fakta">
          <dt>Kund</dt><dd>{a.kund}</dd>
          <dt>Serienummer</dt><dd>{a.serienummer}</dd>
          <dt>Verkstad</dt><dd>{a.verkstad ?? 'Inte vald än'}</dd>
          <dt>Garanti enligt kunden</dt>
          <dd>{a.garanti && a.inkopsdatum ? `Ja, köpt ${dag.format(new Date(a.inkopsdatum))}` : 'Nej'}</dd>
          <dt>Kundens beskrivning</dt><dd>{a.felbeskrivning}</dd>
          {a.felorsak && <><dt>Felorsak</dt><dd>{a.felorsak}</dd></>}
        </dl>
      </div>

      {bas === '/koordinator' && a.status === 'Anmald' && (
        <ValjVerkstad arende={a} sparad={verkstadSparad} hannFore={hannFore} />
      )}
      {a.status === 'Anmald' && a.verkstad && (
        <div className="lada atgard">
          <p>Har paketet kommit? Kontrollera att numret på lappen är <b className="nummer">{a.arendenummer}</b>.</p>
          <button className="primar" onClick={mottagen} disabled={markerar}>
            {markerar ? 'Sparar…' : 'Kameran har kommit – markera mottagen'}
          </button>
        </div>
      )}
      {a.offert && <OffertVisning offert={a.offert} />}
      {bas === '/tekniker' && a.status === 'Felsokning' && !a.offert && (
        <SkrivOffert arende={a} sparad={offertSkickad} hannFore={hannFore} />
      )}
      {bas === '/tekniker' && a.status !== 'Anmald' && a.status !== 'Felsokning' && (
        <UppdateraStatus key={a.status} arende={a} sparad={statusSparad} hannFore={hannFore} />
      )}
      {meddelande && <p className="fel" role="alert">{meddelande}</p>}
      {klart && <p className="klart" role="status">{klart}</p>}

      <h2>Historik</h2>
      <ol className="historik">
        {a.historik.map((h, i) => (
          <li key={i}>
            <b>{statustext[h.status]}</b> <span className="liten">{dagOchTid.format(new Date(h.tid))}</span>
            {h.kommentar && <div>{h.kommentar}</div>}
          </li>
        ))}
      </ol>
    </section>
  )
}
