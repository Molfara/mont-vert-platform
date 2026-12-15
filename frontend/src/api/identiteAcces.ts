import { ApiError, requete } from './http'

/** Permissions renvoyées par le backend (module IdentiteAcces). L'UI s'en sert pour masquer les actions ;
 *  le contrôle réel est fait côté serveur. */
export const Permissions = {
  LirePatients: 'dossier-patient.patients.lire',
  CreerPatient: 'dossier-patient.patients.creer',
  LireAllergies: 'dossier-patient.allergies.lire',
  DeclarerAllergie: 'dossier-patient.allergies.declarer',
} as const

export type Permission = (typeof Permissions)[keyof typeof Permissions]

export interface Utilisateur {
  identifiant: string
  nom: string
  roles: string[]
  specialite: string | null
  permissions: string[]
}

export const libellesRoles: Record<string, string> = {
  medecin: 'Médecin',
  infirmier: 'Infirmier',
  accueil: 'Accueil',
  cuisine: 'Cuisine',
  entretien: 'Entretien',
  rh: 'Ressources humaines',
  'parc-auto': 'Parc automobile',
  dsi: 'Service informatique',
  direction: 'Direction',
  dpo: 'DPO',
}

export const libellesSpecialites: Record<string, string> = {
  generaliste: 'Généraliste',
  cardiologue: 'Cardiologue',
  'chirurgien-orthopediste': 'Chirurgien orthopédiste',
}

const base = '/api/identite-acces'

/** Utilisateur connecté, ou null s'il n'y a pas de session. */
export async function obtenirUtilisateur(): Promise<Utilisateur | null> {
  try {
    return await requete<Utilisateur>(`${base}/moi`)
  } catch (err) {
    if (err instanceof ApiError && err.status === 401) return null
    throw err
  }
}

export function peut(utilisateur: Utilisateur, permission: Permission): boolean {
  return utilisateur.permissions.includes(permission)
}

export const urlConnexion = `${base}/connexion?retour=/`
export const urlDeconnexion = `${base}/deconnexion`
