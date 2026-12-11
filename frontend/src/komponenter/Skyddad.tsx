import type { ReactNode } from 'react'
import { Navigate } from 'react-router'
import type { Roll } from '../api/klient'
import { useAuth } from '../auth/AuthContext'
import { startsida } from '../auth/startsida'

/** Visar sidan bara för rätt roll. Utloggad skickas till inloggningen, fel roll till sin egen startsida. */
export function Skyddad({ roll, children }: { roll: Roll; children: ReactNode }) {
  const { inloggning } = useAuth()
  if (!inloggning) return <Navigate to="/logga-in" replace />
  if (inloggning.roll !== roll) return <Navigate to={startsida[inloggning.roll]} replace />
  return children
}
