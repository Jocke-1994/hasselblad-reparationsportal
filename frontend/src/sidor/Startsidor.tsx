import { MatvardeRutor } from '../komponenter/MatvardeRutor'
import { useEffect, useState } from 'react'
import { ApiFel } from '../api/klient'
import { inkorg, verkstadensArenden, type VerkstadRad } from '../api/personal'
import { useAuth } from '../auth/AuthContext'
import { PersonalLista } from '../komponenter/PersonalLista'
import { SokArende } from '../komponenter/SokArende'

/**
 * Hämtar en lista när sidan öppnas. Gemensamt för inkorgen och verkstadens ärenden, som bara skiljer sig
 * i vilken lista som hämtas.
 */
function useLista(hamtaLista: () => Promise<VerkstadRad[]>, felText: string) {
  const { loggaUt } = useAuth()
  const [rader, setRader] = useState<VerkstadRad[] | null>(null)
  const [fel, setFel] = useState<string | null>(null)

  useEffect(() => {
    let aktuell = true
    hamtaLista()
      .then((r) => aktuell && setRader(r))
      .catch((err) => {
        if (!aktuell) return
        if (err instanceof ApiFel && err.status === 401) loggaUt()
        else setFel(felText)
      })
    return () => {
      aktuell = false // sidan lämnades innan svaret kom
    }
  }, [hamtaLista, felText, loggaUt])

  return { rader, fel }
}

/**
 * V-7 Verkstadens ärenden (US-3.1, UC-6 steg 1): allt som ligger på teknikerns verkstad och inte är avslutat,
 * äldst först. Överst sökningen på ärendenumret från lappen (US-2.3), eftersom ett paket på bänken är det
 * vanligaste skälet att öppna sidan.
 */
export function VerkstadensArenden() {
  const { rader, fel } = useLista(verkstadensArenden, 'Ärendena kunde inte hämtas. Försök igen om en stund.')

  return (
    <>
      <h1>Verkstadens ärenden</h1>
      <h2>Har ett paket kommit?</h2>
      <SokArende bas="/tekniker" />

      <h2>På verkstaden{rader && rader.length > 0 && ` (${rader.length})`}</h2>
      <p className="liten">Alla ärenden som inte är avslutade, äldst först. Anmälda är på väg hit.</p>
      {fel && <p className="fel" role="alert">{fel}</p>}
      {!fel && rader === null && <p className="liten">Hämtar ärendena…</p>}
      {rader?.length === 0 && (
        <div className="lada tom">
          <p>Inga ärenden på verkstaden just nu.</p>
        </div>
      )}
      {rader && rader.length > 0 && <PersonalLista rader={rader} bas="/tekniker" />}
    </>
  )
}

/**
 * V-5 Inkorg (US-2.1, UC-2 steg 1): nya ärenden som väntar på att koordinatorn väljer verkstad, äldst först.
 * Kunden kan inte skicka kameran förrän verkstaden är vald, så det som ligger här håller kunden väntande.
 * Under listan finns sökningen, koordinatorns reserv när teknikern inte hinner ta emot ett paket (A-1).
 */
export function Inkorg() {
  const { rader, fel } = useLista(inkorg, 'Inkorgen kunde inte hämtas. Försök igen om en stund.')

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
      {rader && rader.length > 0 && <PersonalLista rader={rader} bas="/koordinator" />}

      <h2>Ta emot ett paket</h2>
      <p className="liten">Om teknikern inte hinner kan du markera kameran mottagen själv.</p>
      <SokArende bas="/koordinator" />

      <h2>Mätvärden</h2>
      <p className="liten">Räknas ur alla verkstäders ärenden (06).</p>
      <MatvardeRutor />
    </>
  )
}
