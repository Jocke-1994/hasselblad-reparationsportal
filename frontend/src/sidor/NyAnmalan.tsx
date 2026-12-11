import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { anmal, type NyAnmalan as Anmalan } from '../api/arenden'
import { ApiFel } from '../api/klient'
import { useAuth } from '../auth/AuthContext'

type Falt = 'modell' | 'serienummer' | 'felbeskrivning' | 'inkopsdatum'
type Fel = Partial<Record<Falt, string>>

/** Förslag i listan. Andra modeller går också att skriva in. */
const MODELLER = ['X2D 100C', 'X2D II 100C', '907X 50C', 'X1D II 50C']

/** Samma kontroller som API:t gör, så att kunden ser felen direkt. API:t kontrollerar ändå. */
function kontrollera(a: Anmalan): Fel {
  const fel: Fel = {}
  if (!a.modell.trim()) fel.modell = 'Ange modell.'
  if (!a.serienummer.trim()) fel.serienummer = 'Ange serienummer.'
  if (!a.felbeskrivning.trim()) fel.felbeskrivning = 'Beskriv felet.'
  if (a.garanti && !a.inkopsdatum) fel.inkopsdatum = 'Inköpsdatum krävs vid garanti.'
  return fel
}

/** API:t svarar med fältnamn som "Felbeskrivning". Gör om dem till formulärets namn. */
function faltFel(apiFel: Record<string, string[]>): Fel {
  const fel: Fel = {}
  for (const [nyckel, texter] of Object.entries(apiFel)) {
    const falt = nyckel.replace(/^\$\./, '').toLowerCase() as Falt
    fel[falt] = texter[0]
  }
  return fel
}

/** V-3 Ny anmälan (US-1.1, UC-1). */
export function NyAnmalan() {
  const { loggaUt } = useAuth()
  const navigera = useNavigate()
  const [anmalan, setAnmalan] = useState<Anmalan>({
    modell: '',
    serienummer: '',
    felbeskrivning: '',
    garanti: false,
    inkopsdatum: null,
  })
  const [fel, setFel] = useState<Fel>({})
  const [serverfel, setServerfel] = useState<string | null>(null)
  const [skickar, setSkickar] = useState(false)
  // Dagens datum i webbläsarens tid (sv-SE ger formatet 2026-12-11), som högsta inköpsdatum.
  const [idag] = useState(() => new Date().toLocaleDateString('sv-SE'))

  function andra<K extends keyof Anmalan>(falt: K, varde: Anmalan[K]) {
    setAnmalan((a) => ({ ...a, [falt]: varde }))
  }

  async function skicka(e: FormEvent) {
    e.preventDefault()
    setServerfel(null)
    const nyaFel = kontrollera(anmalan)
    setFel(nyaFel)
    if (Object.keys(nyaFel).length > 0) return

    setSkickar(true)
    try {
      const arende = await anmal({ ...anmalan, inkopsdatum: anmalan.garanti ? anmalan.inkopsdatum : null })
      navigera('/kund/anmald', { state: arende, replace: true })
    } catch (err) {
      if (err instanceof ApiFel && err.status === 401) {
        loggaUt() // 4c: inloggningen har gått ut. Skyddad skickar till inloggningen.
      } else if (err instanceof ApiFel && err.status === 400) {
        setFel(faltFel(err.falt))
      } else {
        // 4d: det kunden skrivit ligger kvar i formuläret.
        setServerfel('Anmälan kunde inte skickas. Försök igen om en stund.')
      }
    } finally {
      setSkickar(false)
    }
  }

  return (
    <section>
      <Link to="/kund">← Mina ärenden</Link>
      <h1>Ny anmälan</h1>
      <form className="lada" onSubmit={skicka} noValidate>
        <p className="liten">En anmälan per kamera.</p>

        <label htmlFor="modell">Modell</label>
        <input id="modell" list="modeller" value={anmalan.modell} aria-invalid={!!fel.modell}
          onChange={(e) => andra('modell', e.target.value)} />
        <datalist id="modeller">
          {MODELLER.map((m) => <option key={m} value={m} />)}
        </datalist>
        {fel.modell && <p className="fel">{fel.modell}</p>}

        <label htmlFor="serienummer">Serienummer</label>
        <input id="serienummer" placeholder="t.ex. XX-000123" value={anmalan.serienummer} aria-invalid={!!fel.serienummer}
          onChange={(e) => andra('serienummer', e.target.value)} />
        {fel.serienummer && <p className="fel">{fel.serienummer}</p>}

        <label htmlFor="felbeskrivning">Vad är fel?</label>
        <textarea id="felbeskrivning" rows={4} placeholder="Beskriv felet och när det händer"
          value={anmalan.felbeskrivning} aria-invalid={!!fel.felbeskrivning}
          onChange={(e) => andra('felbeskrivning', e.target.value)} />
        {fel.felbeskrivning && <p className="fel">{fel.felbeskrivning}</p>}

        <label className="kryss">
          <input type="checkbox" checked={anmalan.garanti} onChange={(e) => andra('garanti', e.target.checked)} />
          Jag tror att det är ett garantiärende
        </label>
        {anmalan.garanti && (
          <>
            <label htmlFor="inkopsdatum">Inköpsdatum</label>
            <input id="inkopsdatum" type="date" value={anmalan.inkopsdatum ?? ''} aria-invalid={!!fel.inkopsdatum}
              max={idag}
              onChange={(e) => andra('inkopsdatum', e.target.value || null)} />
          </>
        )}
        {fel.inkopsdatum && <p className="fel">{fel.inkopsdatum}</p>}

        {serverfel && <p className="fel" role="alert">{serverfel}</p>}
        <div className="knappar">
          <button className="primar" type="submit" disabled={skickar}>
            {skickar ? 'Skickar…' : 'Skicka anmälan'}
          </button>
          <Link to="/kund">Avbryt</Link>
        </div>
      </form>
    </section>
  )
}
