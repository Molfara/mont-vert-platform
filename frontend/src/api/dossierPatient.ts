import { requete } from './http'

export type Criticite = 'Faible' | 'Elevee' | 'Vitale'

export const libellesCriticite: Record<Criticite, string> = {
  Vitale: 'Vitale',
  Elevee: 'Élevée',
  Faible: 'Faible',
}

export interface PatientResume {
  id: string
  nom: string
  prenom: string
  dateNaissance: string // AAAA-MM-JJ
}

export interface Allergie {
  id: string
  libelle: string
  criticite: Criticite
  declareeLe: string
}

export interface PatientDetail extends PatientResume {
  allergies: Allergie[]
}

const base = '/api/dossier-patient/patients'

export function rechercherPatients(recherche: string) {
  const params = recherche.trim() ? `?recherche=${encodeURIComponent(recherche.trim())}` : ''
  return requete<PatientResume[]>(`${base}${params}`)
}

export function obtenirPatient(id: string) {
  return requete<PatientDetail>(`${base}/${id}`)
}

export function creerPatient(patient: { nom: string; prenom: string; dateNaissance: string }) {
  return requete<PatientResume>(base, { method: 'POST', body: JSON.stringify(patient) })
}

export function declarerAllergie(patientId: string, allergie: { libelle: string; criticite: Criticite | '' }) {
  return requete<Allergie>(`${base}/${patientId}/allergies`, {
    method: 'POST',
    body: JSON.stringify({ libelle: allergie.libelle, criticite: allergie.criticite || null }),
  })
}
