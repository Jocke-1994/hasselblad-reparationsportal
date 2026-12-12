import { Link } from 'react-router'
import { statustext } from '../api/arenden'
import type { VerkstadRad } from '../api/personal'

const datum = new Intl.DateTimeFormat('sv-SE', { day: 'numeric', month: 'short', year: 'numeric' })

/** Ärenden i personalens listor (inkorgen US-2.1, verkstadens ärenden US-3.1): kamera, nummer, kund och status. */
export function PersonalLista({ rader, bas }: { rader: VerkstadRad[]; bas: '/tekniker' | '/koordinator' }) {
  return (
    <ul className="lista">
      {rader.map((r) => (
        <li key={r.id}>
          <Link className="lada rad" to={`${bas}/arenden/${r.id}`}>
            <div>
              <b>{r.modell}</b> · {r.serienummer}
              <div className="liten">
                <span className="nummer">{r.arendenummer}</span> · {r.kund} · anmäld {datum.format(new Date(r.skapad))}
              </div>
            </div>
            <span className="status">{statustext[r.status]}</span>
          </Link>
        </li>
      ))}
    </ul>
  )
}
