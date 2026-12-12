import type { ReactNode } from 'react'
import type { Offert } from '../api/arenden'

const kronor = new Intl.NumberFormat('sv-SE', { style: 'currency', currency: 'SEK', maximumFractionDigits: 0 })
const dag = new Intl.DateTimeFormat('sv-SE', { day: 'numeric', month: 'short', year: 'numeric' })
const svarText: Record<Offert['svar'], string> = {
  Obesvarad: 'Väntar på kundens svar',
  Godkand: 'Godkänd',
  Nekad: 'Nekad',
}

/** Offerten som den skickades (US-3.3). Samma för kund och personal. Kundens knappar (US-1.4) läggs in som children. */
export function OffertVisning({ offert, children }: { offert: Offert; children?: ReactNode }) {
  return (
    <div className="lada offert">
      <h2>Offert</h2>
      <p className="belopp">{kronor.format(offert.beloppKr)}</p>
      {offert.garanti && <p className="liten">Reparationen täcks av garantin.</p>}
      <dl className="fakta">
        <dt>Åtgärd</dt><dd>{offert.atgard}</dd>
        <dt>Beräknad tid</dt><dd>{offert.beraknadeDagar} arbetsdagar efter godkännande</dd>
        <dt>Skickad</dt><dd>{dag.format(new Date(offert.skickad))}</dd>
        <dt>Svar</dt><dd>{svarText[offert.svar]}{offert.besvarad && `, ${dag.format(new Date(offert.besvarad))}`}</dd>
      </dl>
      {children}
    </div>
  )
}
