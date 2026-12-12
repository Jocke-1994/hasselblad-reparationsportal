import { createContext, useCallback, useContext, useState, type ReactNode } from 'react'
import { hamta, sparadInloggning, type Inloggning } from '../api/klient'

type Auth = {
  inloggning: Inloggning | null
  loggaIn: (epost: string, losenord: string) => Promise<Inloggning>
  skapaKonto: (namn: string, epost: string, losenord: string) => Promise<Inloggning>
  loggaUt: () => void
}

const AuthContext = createContext<Auth | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [inloggning, setInloggning] = useState(sparadInloggning.las)

  const loggaIn = useCallback(async (epost: string, losenord: string) => {
    const ny = await hamta<Inloggning>('/api/auth/logga-in', {
      method: 'POST',
      body: JSON.stringify({ epost, losenord }),
    })
    sparadInloggning.spara(ny)
    setInloggning(ny)
    return ny
  }, [])

  /** US-4.2: skapar ett kundkonto och loggar in direkt. */
  const skapaKonto = useCallback(async (namn: string, epost: string, losenord: string) => {
    const ny = await hamta<Inloggning>('/api/auth/registrera', {
      method: 'POST',
      body: JSON.stringify({ namn, epost, losenord }),
    })
    sparadInloggning.spara(ny)
    setInloggning(ny)
    return ny
  }, [])

  const loggaUt = useCallback(() => {
    sparadInloggning.rensa()
    setInloggning(null)
  }, [])

  return <AuthContext.Provider value={{ inloggning, loggaIn, skapaKonto, loggaUt }}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const auth = useContext(AuthContext)
  if (!auth) throw new Error('useAuth måste användas inuti AuthProvider')
  return auth
}
