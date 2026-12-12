import { useState, type FormEvent } from 'react'
import { ApiFel } from '../api/klient'
import { skickaOffert, type PersonalArende } from '../api/personal'
import { useAuth } from '../auth/AuthContext'

type Falt = 'Felorsak' | 'Atgard' | 'BeloppKr' | 'BeraknadeDagar'

/**
 * US-3.3, UC-3: teknikern skriver felorsak och offert. Reglerna (belopp, tid, en offert per ärende) ligger
 * i domänen. Formuläret kollar bara att fälten är ifyllda, och visar serverns fel vid rätt fält.
 */
export function SkrivOffert({ arende, sparad, hannFore }: {
  arende: PersonalArende
  sparad: (a: PersonalArende) => void
  hannFore: (meddelande: string) => void
}) {
  const { loggaUt } = useAuth()
  const [felorsak, setFelorsak] = useState('')
  const [atgard, setAtgard] = useState('')
  const [belopp, setBelopp] = useState('')
  const [dagar, setDagar] = useState('')
  const [garanti, setGaranti] = useState(false)
  const [fel, setFel] = useState<Partial<Record<Falt, string>>>({})
  const [serverfel, setServerfel] = useState<string | null>(null)
  const [skickar, setSkickar] = useState(false)

  async function skicka(e: FormEvent) {
    e.preventDefault()
    const nyaFel: Partial<Record<Falt, string>> = {}
    if (!felorsak.trim()) nyaFel.Felorsak = 'Skriv vad som är fel.'
    if (!atgard.trim()) nyaFel.Atgard = 'Skriv vad som ska göras.'
    if (!garanti && belopp === '') nyaFel.BeloppKr = 'Ange ett belopp i hela kronor, 0 eller mer.'
    if (dagar === '') nyaFel.BeraknadeDagar = 'Ange beräknad tid i arbetsdagar.'
    setFel(nyaFel)
    setServerfel(null)
    if (Object.keys(nyaFel).length > 0) return

    setSkickar(true)
    try {
      sparad(await skickaOffert(arende.id, {
        felorsak, atgard, garanti,
        beloppKr: garanti ? 0 : Number(belopp),
        beraknadeDagar: Number(dagar),
      }))
    } catch (err) {
      if (err instanceof ApiFel && err.status === 401) loggaUt()
      else if (err instanceof ApiFel && err.status === 409) hannFore(err.message)
      else if (err instanceof ApiFel && err.status === 400)
        setFel(Object.fromEntries(Object.entries(err.falt).map(([k, v]) => [k, v[0]])))
      else setServerfel('Offerten gick inte att skicka. Försök igen.')
    } finally {
      setSkickar(false)
    }
  }

  return (
    <form className="lada atgard" onSubmit={skicka} noValidate>
      <h2>Skriv offert</h2>
      <p className="liten">
        Kunden ser felorsaken och offerten och godkänner eller nekar.
        {arende.garanti && arende.inkopsdatum && ' Kunden tror att det är ett garantiärende.'}
      </p>

      <label htmlFor="felorsak">Vad är fel? (felorsak)</label>
      <textarea id="felorsak" rows={3} maxLength={2000} value={felorsak} aria-invalid={!!fel.Felorsak}
        onChange={(e) => setFelorsak(e.target.value)} />
      {fel.Felorsak && <p className="fel">{fel.Felorsak}</p>}

      <label htmlFor="atgard">Vad ska göras? (åtgärd)</label>
      <textarea id="atgard" rows={3} maxLength={2000} value={atgard} aria-invalid={!!fel.Atgard}
        onChange={(e) => setAtgard(e.target.value)} />
      {fel.Atgard && <p className="fel">{fel.Atgard}</p>}

      <label className="kryss">
        <input type="checkbox" checked={garanti} onChange={(e) => setGaranti(e.target.checked)} />
        Täcks av garantin (0 kr)
      </label>

      <div className="tva">
        <div>
          <label htmlFor="belopp">Belopp (kr)</label>
          <input id="belopp" type="number" inputMode="numeric" min={0} step={1} disabled={garanti}
            value={garanti ? '0' : belopp} aria-invalid={!!fel.BeloppKr} onChange={(e) => setBelopp(e.target.value)} />
          {fel.BeloppKr && <p className="fel">{fel.BeloppKr}</p>}
        </div>
        <div>
          <label htmlFor="dagar">Beräknad tid (arbetsdagar)</label>
          <input id="dagar" type="number" inputMode="numeric" min={1} max={365} step={1}
            value={dagar} aria-invalid={!!fel.BeraknadeDagar} onChange={(e) => setDagar(e.target.value)} />
          {fel.BeraknadeDagar && <p className="fel">{fel.BeraknadeDagar}</p>}
        </div>
      </div>

      {serverfel && <p className="fel" role="alert">{serverfel}</p>}
      <button className="primar" type="submit" disabled={skickar}>{skickar ? 'Skickar…' : 'Skicka offerten'}</button>
    </form>
  )
}
