import { useEffect, useState, type FormEvent } from 'react'
import { ApiFel } from '../api/klient'
import { valjVerkstad, verkstader, type PersonalArende, type Verkstad } from '../api/personal'
import { useAuth } from '../auth/AuthContext'

/**
 * US-2.2, UC-2 steg 3: koordinatorn väljer verkstad innan kunden skickar kameran. Systemet föreslår inget (A-9),
 * men regeln från Jo står vid varje alternativ: Göteborg tar alla modeller, en partner bara äldre och enklare.
 */
export function ValjVerkstad({ arende, sparad, hannFore }: {
  arende: PersonalArende
  sparad: (a: PersonalArende) => void
  hannFore: (meddelande: string) => void
}) {
  const { loggaUt } = useAuth()
  const [lista, setLista] = useState<Verkstad[] | null>(null)
  const [vald, setVald] = useState('')
  const [fel, setFel] = useState<string | null>(null)
  const [sparar, setSparar] = useState(false)

  useEffect(() => {
    let aktuell = true
    verkstader()
      .then((v) => aktuell && setLista(v))
      .catch((err) => {
        if (!aktuell) return
        if (err instanceof ApiFel && err.status === 401) loggaUt()
        else setFel('Verkstäderna kunde inte hämtas. Ladda om sidan.')
      })
    return () => {
      aktuell = false
    }
  }, [loggaUt])

  async function spara(e: FormEvent) {
    e.preventDefault()
    if (!vald) {
      setFel('Välj en verkstad.')
      return
    }
    setFel(null)
    setSparar(true)
    try {
      sparad(await valjVerkstad(arende.id, vald))
      setVald('')
    } catch (err) {
      if (err instanceof ApiFel && err.status === 401) loggaUt()
      else if (err instanceof ApiFel && err.status === 409) hannFore(err.message)
      else if (err instanceof ApiFel && err.status === 400) setFel(err.falt.VerkstadId?.[0] ?? 'Välj en verkstad.')
      else setFel('Det gick inte att spara. Försök igen.')
    } finally {
      setSparar(false)
    }
  }

  const andra = lista?.filter((v) => v.namn !== arende.verkstad) ?? []
  return (
    <form className="lada atgard" onSubmit={spara}>
      <p>
        {arende.verkstad
          ? <>Kameran är inte mottagen än, så verkstaden går att byta. Kunden ser då den nya adressen.</>
          : <>Ärendet har ingen verkstad än. Kunden får adressen och kan skicka kameran först när du har valt.</>}
      </p>
      <label htmlFor="verkstad">{arende.verkstad ? 'Byt verkstad' : 'Välj verkstad'}</label>
      <div className="sokfalt">
        <select id="verkstad" value={vald} onChange={(e) => setVald(e.target.value)} disabled={!lista}
          aria-invalid={fel ? true : undefined} aria-describedby={fel ? 'verkstad-fel' : undefined}>
          <option value="">{lista ? 'Välj…' : 'Hämtar verkstäder…'}</option>
          {andra.map((v) => (
            <option key={v.id} value={v.id}>
              {v.namn} – {v.arPartner ? 'äldre och enklare modeller' : 'alla modeller'}
            </option>
          ))}
        </select>
        <button className="primar" type="submit" disabled={sparar || !lista}>
          {sparar ? 'Sparar…' : 'Spara'}
        </button>
      </div>
      {fel && <p id="verkstad-fel" className="fel" role="alert">{fel}</p>}
    </form>
  )
}
