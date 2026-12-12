import { useState, type FormEvent } from 'react'
import { Link, Navigate, useNavigate } from 'react-router'
import { ApiFel } from '../api/klient'
import { useAuth } from '../auth/AuthContext'
import { startsida } from '../auth/startsida'

type Falt = 'Namn' | 'Epost' | 'Losenord'

/** V-1 Skapa konto (US-4.2). Nya konton blir alltid Kund, och kunden loggas in direkt. */
export function SkapaKonto() {
  const { inloggning, skapaKonto } = useAuth()
  const navigera = useNavigate()
  const [namn, setNamn] = useState('')
  const [epost, setEpost] = useState('')
  const [losenord, setLosenord] = useState('')
  const [skickar, setSkickar] = useState(false)
  const [fel, setFel] = useState<Partial<Record<Falt, string>>>({})
  const [serverfel, setServerfel] = useState<string | null>(null)

  if (inloggning) return <Navigate to={startsida[inloggning.roll]} replace />

  async function skicka(e: FormEvent) {
    e.preventDefault()
    const nyaFel: Partial<Record<Falt, string>> = {}
    if (!namn.trim()) nyaFel.Namn = 'Skriv ditt namn.'
    if (!/^\S+@\S+\.\S+$/.test(epost.trim())) nyaFel.Epost = 'Ange en giltig e-post.'
    if (losenord.length < 12) nyaFel.Losenord = 'Lösenordet måste ha minst 12 tecken.'
    setFel(nyaFel)
    setServerfel(null)
    if (Object.keys(nyaFel).length > 0) return

    setSkickar(true)
    try {
      await skapaKonto(namn.trim(), epost.trim(), losenord)
      navigera('/kund', { replace: true })
    } catch (err) {
      if (err instanceof ApiFel && err.status === 400)
        setFel(Object.fromEntries(Object.entries(err.falt).map(([k, v]) => [k, v[0]])))
      else if (err instanceof ApiFel && err.status === 409) setServerfel(err.message)
      else setServerfel('Servern svarar inte. Försök igen om en stund.')
    } finally {
      setSkickar(false)
    }
  }

  return (
    <section className="lada smal">
      <h1>Skapa konto</h1>
      <p className="liten">Med ett konto kan du anmäla en reparation och följa den.</p>
      <form onSubmit={skicka} noValidate>
        <label htmlFor="namn">Namn</label>
        <input id="namn" autoComplete="name" value={namn} onChange={(e) => setNamn(e.target.value)}
          aria-invalid={!!fel.Namn} aria-describedby={fel.Namn ? 'namn-fel' : undefined} />
        {fel.Namn && <p id="namn-fel" className="fel">{fel.Namn}</p>}

        <label htmlFor="epost">E-post</label>
        <input id="epost" type="email" autoComplete="email" value={epost} onChange={(e) => setEpost(e.target.value)}
          aria-invalid={!!fel.Epost} aria-describedby={fel.Epost ? 'epost-fel' : undefined} />
        {fel.Epost && <p id="epost-fel" className="fel">{fel.Epost}</p>}

        <label htmlFor="losenord">Lösenord, minst 12 tecken</label>
        <input id="losenord" type="password" autoComplete="new-password" value={losenord} onChange={(e) => setLosenord(e.target.value)}
          aria-invalid={!!fel.Losenord} aria-describedby={fel.Losenord ? 'losenord-fel' : undefined} />
        {fel.Losenord && <p id="losenord-fel" className="fel">{fel.Losenord}</p>}

        {serverfel && <p className="fel" role="alert">{serverfel}</p>}
        <button className="primar" type="submit" disabled={skickar}>
          {skickar ? 'Skapar kontot…' : 'Skapa konto'}
        </button>
      </form>
      <p className="liten">
        Har du redan ett konto? <Link to="/logga-in">Logga in</Link>
      </p>
    </section>
  )
}
