const TOKEN_NYCKEL = 'reparationsportal.inloggning'

/** Fel från API:t, med statuskoden och texten ur ProblemDetails. */
export class ApiFel extends Error {
  readonly status: number
  readonly falt: Record<string, string[]>

  constructor(status: number, meddelande: string, falt: Record<string, string[]> = {}) {
    super(meddelande)
    this.status = status
    this.falt = falt
  }
}

export type Inloggning = { token: string; giltigTill: string; namn: string; roll: Roll }
export type Roll = 'Kund' | 'Tekniker' | 'Koordinator'

/** Inloggningen sparas i sessionStorage: den överlever en omladdning men försvinner när fliken stängs. */
export const sparadInloggning = {
  las(): Inloggning | null {
    const text = sessionStorage.getItem(TOKEN_NYCKEL)
    if (!text) return null
    const inloggning = JSON.parse(text) as Inloggning
    return new Date(inloggning.giltigTill) > new Date() ? inloggning : null
  },
  spara(inloggning: Inloggning) {
    sessionStorage.setItem(TOKEN_NYCKEL, JSON.stringify(inloggning))
  },
  rensa() {
    sessionStorage.removeItem(TOKEN_NYCKEL)
  },
}

/** Hämtar JSON från API:t och skickar med token om användaren är inloggad. Kastar ApiFel om svaret inte är 2xx. */
export async function hamta<T>(sokvag: string, init?: RequestInit): Promise<T> {
  const token = sparadInloggning.las()?.token
  const svar = await fetch(sokvag, {
    ...init,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...init?.headers,
    },
  })
  if (!svar.ok) {
    const problem = await svar.json().catch(() => null)
    throw new ApiFel(svar.status, problem?.title ?? `Något gick fel (${svar.status})`, problem?.errors ?? {})
  }
  return (await svar.json()) as T
}
