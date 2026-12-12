import { useState, type FormEvent } from 'react'
import { statustext, type Status } from '../api/arenden'
import { ApiFel } from '../api/klient'
import { uppdateraStatus, type PersonalArende } from '../api/personal'
import { useAuth } from '../auth/AuthContext'

/** Vad teknikern ser när nästa steg inte är en status att välja (UC-6, felflöde 2b). */
const vantar: Partial<Record<Status, string>> = {
  Felsokning: 'Nästa steg är att skriva offerten till kunden.',
  OffertSkickad: 'Ärendet väntar på kundens svar på offerten. Bara kunden kan godkänna den.',
}

/**
 * US-3.2, UC-6: teknikern flyttar ärendet ett steg och skriver en kommentar till kunden.
 * Stegen kommer från API:t (domänen), så sidan visar aldrig ett steg som servern skulle neka.
 */
export function UppdateraStatus({ arende, sparad, hannFore }: {
  arende: PersonalArende
  sparad: (a: PersonalArende) => void
  hannFore: (meddelande: string) => void
}) {
  const { loggaUt } = useAuth()
  const steg = arende.nastaSteg
  const [vald, setVald] = useState<Status | ''>(steg.length === 1 ? steg[0] : '')
  const [kommentar, setKommentar] = useState('')
  const [fel, setFel] = useState<string | null>(null)
  const [sparar, setSparar] = useState(false)

  if (steg.length === 0) {
    const text = vantar[arende.status]
    return text ? <div className="lada atgard"><p>{text}</p></div> : null
  }

  async function spara(e: FormEvent) {
    e.preventDefault()
    if (!vald) {
      setFel('Välj en status.')
      return
    }
    setFel(null)
    setSparar(true)
    try {
      sparad(await uppdateraStatus(arende.id, vald, kommentar))
      setKommentar('')
    } catch (err) {
      if (err instanceof ApiFel && err.status === 401) loggaUt()
      else if (err instanceof ApiFel && err.status === 409) hannFore(err.message)
      else if (err instanceof ApiFel && err.status === 400)
        setFel(err.falt.Kommentar?.[0] ?? err.falt.Status?.[0] ?? 'Kontrollera fälten.')
      else setFel('Det gick inte att spara. Försök igen.')
    } finally {
      setSparar(false)
    }
  }

  return (
    <form className="lada atgard" onSubmit={spara}>
      <fieldset className="val">
        <legend>Ny status</legend>
        {steg.map((s) => (
          <label key={s} className="kryss">
            <input type="radio" name="status" value={s} checked={vald === s} onChange={() => setVald(s)} />
            {statustext[s]}
          </label>
        ))}
      </fieldset>
      <label htmlFor="kommentar">Kommentar till kunden (frivillig)</label>
      <textarea id="kommentar" rows={3} maxLength={1000} value={kommentar}
        placeholder="T.ex. vad du har hittat eller gjort" onChange={(e) => setKommentar(e.target.value)} />
      {fel && <p className="fel" role="alert">{fel}</p>}
      <button className="primar" type="submit" disabled={sparar}>{sparar ? 'Sparar…' : 'Spara status'}</button>
    </form>
  )
}
