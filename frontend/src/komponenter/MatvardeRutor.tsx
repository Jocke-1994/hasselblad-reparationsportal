import { useEffect, useState } from 'react'
import { matvarden, type Matvarden } from '../api/personal'

const procent = new Intl.NumberFormat('sv-SE', { style: 'percent', maximumFractionDigits: 0 })
const dagar = new Intl.NumberFormat('sv-SE', { maximumFractionDigits: 1 })

/** M-1 och M-2 för koordinatorn. Visar målet bredvid, och om värdet når det. */
export function MatvardeRutor() {
  const [varden, setVarden] = useState<Matvarden | null>(null)
  const [fel, setFel] = useState(false)

  useEffect(() => {
    let aktuell = true
    matvarden()
      .then((v) => aktuell && setVarden(v))
      .catch(() => aktuell && setFel(true))
    return () => {
      aktuell = false
    }
  }, [])

  if (fel) return <p className="liten">Mätvärdena kunde inte hämtas.</p>
  if (!varden) return <p className="liten">Räknar mätvärdena…</p>

  const { m1, m2 } = varden
  return (
    <div className="matvarden">
      <div className="lada">
        <p className="liten">M-1 · Mottagen till offert (median)</p>
        <p className="tal">{m1.medianArbetsdagar === null ? '–' : `${dagar.format(m1.medianArbetsdagar)} arbetsdagar`}</p>
        <p className="liten">
          Mål: högst {m1.malArbetsdagar}
          {m1.medianArbetsdagar !== null && (m1.medianArbetsdagar <= m1.malArbetsdagar ? ' · nås' : ' · nås inte')}
          {' · '}
          {m1.antal} ärenden
        </p>
      </div>
      <div className="lada">
        <p className="liten">M-2 · Offerter besvarade inom 48 h</p>
        <p className="tal">{m2.andel === null ? '–' : procent.format(m2.andel)}</p>
        <p className="liten">
          Mål: minst {procent.format(m2.mal)}
          {m2.andel !== null && (m2.andel >= m2.mal ? ' · nås' : ' · nås inte')}
          {' · '}
          {m2.inomTid} av {m2.raknade}
        </p>
      </div>
    </div>
  )
}
