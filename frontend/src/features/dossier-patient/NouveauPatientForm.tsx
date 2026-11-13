import { useState, type FormEvent } from 'react'
import { creerPatient, type PatientResume } from '../../api/dossierPatient'
import { ApiError } from '../../api/http'
import { ChampTexte } from './ChampTexte'

interface Props {
  onCree: (patient: PatientResume) => void
  onAnnuler: () => void
}

export function NouveauPatientForm({ onCree, onAnnuler }: Props) {
  const [nom, setNom] = useState('')
  const [prenom, setPrenom] = useState('')
  const [dateNaissance, setDateNaissance] = useState('')
  const [erreur, setErreur] = useState<ApiError | null>(null)
  const [envoi, setEnvoi] = useState(false)
  const [aujourdhui] = useState(() => new Date().toISOString().slice(0, 10))

  async function soumettre(e: FormEvent) {
    e.preventDefault()
    setEnvoi(true)
    setErreur(null)
    try {
      onCree(await creerPatient({ nom, prenom, dateNaissance }))
    } catch (err) {
      setErreur(err instanceof ApiError ? err : new ApiError(0, 'Le serveur ne répond pas.'))
    } finally {
      setEnvoi(false)
    }
  }

  return (
    <form className="carte" onSubmit={soumettre} noValidate>
      <h2>Nouveau patient</h2>
      <ChampTexte label="Nom" value={nom} onChange={setNom} erreurs={erreur?.erreursParChamp.nom} autoFocus />
      <ChampTexte label="Prénom" value={prenom} onChange={setPrenom} erreurs={erreur?.erreursParChamp.prenom} />
      <ChampTexte
        label="Date de naissance"
        type="date"
        max={aujourdhui}
        value={dateNaissance}
        onChange={setDateNaissance}
        erreurs={erreur?.erreursParChamp.dateNaissance}
      />
      {erreur && Object.keys(erreur.erreursParChamp).length === 0 && (
        <p role="alert" className="alerte">{erreur.message}</p>
      )}
      <div className="actions">
        <button type="submit" disabled={envoi}>{envoi ? 'Enregistrement…' : 'Créer le dossier'}</button>
        <button type="button" className="secondaire" onClick={onAnnuler}>Annuler</button>
      </div>
    </form>
  )
}
