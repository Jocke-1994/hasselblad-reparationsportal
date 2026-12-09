/** Fel från API:t, med statuskoden och texten ur ProblemDetails. */
export class ApiFel extends Error {
  readonly status: number

  constructor(status: number, meddelande: string) {
    super(meddelande)
    this.status = status
  }
}

/** Hämtar JSON från API:t. Kastar ApiFel om svaret inte är 2xx. */
export async function hamta<T>(sokvag: string, init?: RequestInit): Promise<T> {
  const svar = await fetch(sokvag, {
    ...init,
    headers: { 'Content-Type': 'application/json', ...init?.headers },
  })
  if (!svar.ok) {
    const problem = await svar.json().catch(() => null)
    throw new ApiFel(svar.status, problem?.title ?? `Något gick fel (${svar.status})`)
  }
  return (await svar.json()) as T
}
