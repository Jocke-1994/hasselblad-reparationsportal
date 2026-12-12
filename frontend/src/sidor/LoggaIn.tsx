import { useState, type FormEvent } from 'react'
import { Link, Navigate, useNavigate } from 'react-router'
import { ApiFel } from '../api/klient'
import { useAuth } from '../auth/AuthContext'
import { startsida } from '../auth/startsida'

/** V-1 Logga in (US-4.1). */
export function LoggaIn() {
  const { inloggning, loggaIn } = useAuth()
  const navigera = useNavigate()
  const [epost, setEpost] = useState('')
  const [losenord, setLosenord] = useState('')
  const [skickar, setSkickar] = useState(false)
  const [fel, setFel] = useState<string | null>(null)

  if (inloggning) return <Navigate to={startsida[inloggning.roll]} replace />

  async function skicka(e: FormEvent) {
    e.preventDefault()
    setFel(null)
    if (!epost || !losenord) {
      setFel('Fyll i e-post och lösenord.')
      return
    }
    setSkickar(true)
    try {
      const ny = await loggaIn(epost, losenord)
      navigera(startsida[ny.roll], { replace: true })
    } catch (err) {
      setFel(err instanceof ApiFel && err.status !== 500 ? err.message : 'Servern svarar inte. Försök igen om en stund.')
    } finally {
      setSkickar(false)
    }
  }

  return (
    <section className="lada smal">
      <h1>Logga in</h1>
      <form onSubmit={skicka} noValidate>
        <label htmlFor="epost">E-post</label>
        <input id="epost" type="email" autoComplete="username" value={epost} onChange={(e) => setEpost(e.target.value)} />
        <label htmlFor="losenord">Lösenord</label>
        <input id="losenord" type="password" autoComplete="current-password" value={losenord} onChange={(e) => setLosenord(e.target.value)} />
        {fel && <p className="fel" role="alert">{fel}</p>}
        <button className="primar" type="submit" disabled={skickar}>
          {skickar ? 'Loggar in…' : 'Logga in'}
        </button>
      </form>
      <p className="liten">
        Ny kund? <Link to="/skapa-konto">Skapa ett konto</Link>
      </p>
    </section>
  )
}
