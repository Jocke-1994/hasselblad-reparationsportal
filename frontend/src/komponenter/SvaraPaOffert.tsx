import { useState } from 'react'
import { svaraPaOffert, type KundArende } from '../api/arenden'
import { ApiFel } from '../api/klient'
import { useAuth } from '../auth/AuthContext'

const kronor = new Intl.NumberFormat('sv-SE', { style: 'currency', currency: 'SEK', maximumFractionDigits: 0 })

/**
 * US-1.4, UC-4: kunden godkänner eller nekar offerten. Svaret går inte att ändra, så varje val
 * bekräftas i ett andra steg som säger vad som händer.
 */
export function SvaraPaOffert({ arende, besvarad, hannFore }: {
  arende: KundArende
  besvarad: (a: KundArende) => void
  hannFore: (meddelande: string) => void
}) {
  const { loggaUt } = useAuth()
  const [val, setVal] = useState<'godkann' | 'neka' | null>(null)
  const [skickar, setSkickar] = useState(false)
  const [fel, setFel] = useState<string | null>(null)
  const offert = arende.offert!

  async function svara() {
    setFel(null)
    setSkickar(true)
    try {
      besvarad(await svaraPaOffert(arende.id, val === 'godkann'))
    } catch (err) {
      if (err instanceof ApiFel && err.status === 401) loggaUt()
      else if (err instanceof ApiFel && err.status === 409) hannFore(err.message)
      else setFel('Svaret gick inte att skicka. Försök igen.')
    } finally {
      setSkickar(false)
    }
  }

  if (val === null)
    return (
      <div className="knappar">
        <button className="primar" onClick={() => setVal('godkann')}>Godkänn offerten</button>
        <button className="sekundar" onClick={() => setVal('neka')}>Neka</button>
      </div>
    )

  return (
    <div className="bekrafta" role="group" aria-label="Bekräfta ditt svar">
      <p>
        {val === 'godkann'
          ? <>Du godkänner <b>{kronor.format(offert.beloppKr)}</b>. Reparationen börjar, och svaret går inte att ändra.</>
          : <>Du nekar offerten. Kameran skickas tillbaka oreparerad, och svaret går inte att ändra.</>}
      </p>
      {fel && <p className="fel" role="alert">{fel}</p>}
      <div className="knappar">
        <button className="primar" onClick={svara} disabled={skickar}>
          {skickar ? 'Skickar…' : val === 'godkann' ? 'Ja, godkänn' : 'Ja, neka'}
        </button>
        <button className="lank" onClick={() => setVal(null)} disabled={skickar}>Avbryt</button>
      </div>
    </div>
  )
}
