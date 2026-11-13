import { useEffect, useState } from 'react'
import { rechercherPatients, type PatientResume } from '../../api/dossierPatient'
import { ChampTexte } from './ChampTexte'
import { dateFr } from './format'

interface Props {
  selectionId: string | null
  onSelection: (id: string) => void
  /** Change à chaque création de patient, pour recharger la liste. */
  version: number
}

export function ListePatients({ selectionId, onSelection, version }: Props) {
  const [recherche, setRecherche] = useState('')
  const [patients, setPatients] = useState<PatientResume[]>([])
  const [erreur, setErreur] = useState<string | null>(null)

  useEffect(() => {
    let annule = false
    const delai = setTimeout(() => {
      rechercherPatients(recherche)
        .then((resultat) => {
          if (!annule) {
            setPatients(resultat)
            setErreur(null)
          }
        })
        .catch(() => !annule && setErreur('Impossible de charger les patients. Le serveur est-il démarré ?'))
    }, 250)
    return () => {
      annule = true
      clearTimeout(delai)
    }
  }, [recherche, version])

  return (
    <section className="carte" aria-labelledby="titre-patients">
      <h2 id="titre-patients">Patients</h2>
      <ChampTexte label="Rechercher par nom ou prénom" type="search" value={recherche} onChange={setRecherche} />
      {erreur && <p role="alert" className="alerte">{erreur}</p>}
      {!erreur && patients.length === 0 && <p className="vide">Aucun patient trouvé.</p>}
      <ul className="liste-patients">
        {patients.map((p) => (
          <li key={p.id}>
            <button
              type="button"
              className={p.id === selectionId ? 'patient selectionne' : 'patient'}
              aria-current={p.id === selectionId ? 'true' : undefined}
              onClick={() => onSelection(p.id)}
            >
              <span className="patient-nom">{p.nom.toUpperCase()} {p.prenom}</span>
              <span className="patient-date">né(e) le {dateFr(p.dateNaissance)}</span>
            </button>
          </li>
        ))}
      </ul>
    </section>
  )
}
