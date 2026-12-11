import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { statustext } from '../api/arenden'
import { ApiFel } from '../api/klient'
import { sokArende, type VerkstadRad } from '../api/personal'
import { useAuth } from '../auth/AuthContext'

/**
 * Sök på ärendenumret från lappen i paketet (US-2.3, UC-2 steg 1). Används av teknikern
 * och av koordinatorn som reserv. API:t bestämmer vilka ärenden som får visas.
 */
export function SokArende({ bas }: { bas: '/tekniker' | '/koordinator' }) {
  const { loggaUt } = useAuth()
  const [nummer, setNummer] = useState('')
  const [traffar, setTraffar] = useState<VerkstadRad[] | null>(null)
  const [fel, setFel] = useState<string | null>(null)
  const [soker, setSoker] = useState(false)

  async function sok(e: FormEvent) {
    e.preventDefault()
    if (!nummer.trim()) return
    setFel(null)
    setSoker(true)
    try {
      setTraffar(await sokArende(nummer))
    } catch (err) {
      if (err instanceof ApiFel && err.status === 401) loggaUt()
      else setFel('Sökningen gick inte att göra. Försök igen om en stund.')
    } finally {
      setSoker(false)
    }
  }

  return (
    <div className="lada">
      <form className="sokrad" onSubmit={sok} role="search">
        <label htmlFor="nummer">Ärendenummer från lappen i paketet</label>
        <div className="sokfalt">
          <input id="nummer" placeholder="t.ex. R-2026-0043" autoComplete="off" value={nummer}
            onChange={(e) => setNummer(e.target.value)} />
          <button className="primar" type="submit" disabled={soker}>Sök</button>
        </div>
      </form>
      {fel && <p className="fel" role="alert">{fel}</p>}
      {traffar?.length === 0 && (
        <p>Inget ärende med det numret{bas === '/tekniker' ? ' på din verkstad' : ''}. Lämna paketet till koordinatorn.</p>
      )}
      {traffar && traffar.length > 0 && (
        <ul className="lista">
          {traffar.map((r) => (
            <li key={r.id}>
              <Link className="lada rad" to={`${bas}/arenden/${r.id}`}>
                <div>
                  <b>{r.modell}</b> · {r.serienummer}
                  <div className="liten"><span className="nummer">{r.arendenummer}</span> · {r.kund}</div>
                </div>
                <span className="status">{statustext[r.status]}</span>
              </Link>
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
