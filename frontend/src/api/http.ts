/** Erreur renvoyée par l'API, avec les messages par champ quand il s'agit d'une erreur de validation (400). */
export class ApiError extends Error {
  readonly status: number
  readonly erreursParChamp: Record<string, string[]>

  constructor(status: number, message: string, erreursParChamp: Record<string, string[]> = {}) {
    super(message)
    this.status = status
    this.erreursParChamp = erreursParChamp
  }
}

export async function requete<T>(url: string, init?: RequestInit): Promise<T> {
  const response = await fetch(url, {
    ...init,
    headers: { 'Content-Type': 'application/json', ...init?.headers },
  })

  if (!response.ok) {
    const corps = await response.json().catch(() => null)
    const erreurs: Record<string, string[]> = corps?.errors ?? {}
    const message =
      corps?.detail ??
      (response.status === 401 ? 'Votre session a expiré : reconnectez-vous.' : null) ??
      (response.status === 403 ? 'Votre rôle ne permet pas cette action.' : null) ??
      (response.status === 404 ? 'Élément introuvable.' : null) ??
      (Object.keys(erreurs).length > 0 ? 'Certains champs sont invalides.' : null) ??
      `Erreur inattendue (${response.status}).`
    throw new ApiError(response.status, message, erreurs)
  }

  return (await response.json()) as T
}
