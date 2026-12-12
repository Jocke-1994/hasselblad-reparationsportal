import { BrowserRouter, Navigate, Route, Routes } from 'react-router'
import { AuthProvider, useAuth } from './auth/AuthContext'
import { startsida } from './auth/startsida'
import { Skyddad } from './komponenter/Skyddad'
import { Anmald } from './sidor/Anmald'
import { ArendetsSida } from './sidor/ArendetsSida'
import { SkapaKonto } from './sidor/SkapaKonto'
import { LoggaIn } from './sidor/LoggaIn'
import { NyAnmalan } from './sidor/NyAnmalan'
import { PersonalArendeSida } from './sidor/PersonalArendeSida'
import { MinaArenden } from './sidor/MinaArenden'
import { Inkorg, VerkstadensArenden } from './sidor/Startsidor'

function Sidhuvud() {
  const { inloggning, loggaUt } = useAuth()
  return (
    <header className="sidhuvud">
      <span className="logga">Reparationsportal</span>
      {inloggning && (
        <span>
          {inloggning.namn} · {inloggning.roll}{' '}
          <button className="lank" onClick={loggaUt}>Logga ut</button>
        </span>
      )}
    </header>
  )
}

function Start() {
  const { inloggning } = useAuth()
  return <Navigate to={inloggning ? startsida[inloggning.roll] : '/logga-in'} replace />
}

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Sidhuvud />
        <main className="sida">
          <Routes>
            <Route path="/" element={<Start />} />
            <Route path="/logga-in" element={<LoggaIn />} />
            <Route path="/skapa-konto" element={<SkapaKonto />} />
            <Route path="/kund" element={<Skyddad roll="Kund"><MinaArenden /></Skyddad>} />
            <Route path="/kund/ny" element={<Skyddad roll="Kund"><NyAnmalan /></Skyddad>} />
            <Route path="/kund/arenden/:id" element={<Skyddad roll="Kund"><ArendetsSida /></Skyddad>} />
            <Route path="/kund/anmald" element={<Skyddad roll="Kund"><Anmald /></Skyddad>} />
            <Route path="/tekniker" element={<Skyddad roll="Tekniker"><VerkstadensArenden /></Skyddad>} />
            <Route path="/tekniker/arenden/:id" element={<Skyddad roll="Tekniker"><PersonalArendeSida bas="/tekniker" /></Skyddad>} />
            <Route path="/koordinator" element={<Skyddad roll="Koordinator"><Inkorg /></Skyddad>} />
            <Route path="/koordinator/arenden/:id" element={<Skyddad roll="Koordinator"><PersonalArendeSida bas="/koordinator" /></Skyddad>} />
            <Route path="*" element={<Start />} />
          </Routes>
        </main>
      </BrowserRouter>
    </AuthProvider>
  )
}
