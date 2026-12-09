import { useEffect, useState } from 'react'
import { hamta } from './api/klient'

type Halsa = { status: string }

type Lage =
  | { typ: 'laddar' }
  | { typ: 'klar'; halsa: Halsa }
  | { typ: 'fel'; meddelande: string }

export default function App() {
  const [lage, setLage] = useState<Lage>({ typ: 'laddar' })

  useEffect(() => {
    hamta<Halsa>('/api/halsa')
      .then((halsa) => setLage({ typ: 'klar', halsa }))
      .catch((e: Error) => setLage({ typ: 'fel', meddelande: e.message }))
  }, [])

  return (
    <main className="sida">
      <h1>Reparationsportal</h1>
      {lage.typ === 'laddar' && <p>Ansluter till servern…</p>}
      {lage.typ === 'fel' && <p className="fel">Servern svarar inte: {lage.meddelande}</p>}
      {lage.typ === 'klar' && <p>Servern: {lage.halsa.status}</p>}
    </main>
  )
}
