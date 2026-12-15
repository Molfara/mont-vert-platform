import { useEffect, useState, type FormEvent } from 'react'
import {
  declarerAllergie,
  libellesCriticite,
  obtenirPatient,
  type Criticite,
  type PatientDetail,
} from '../../api/dossierPatient'
import { ApiError } from '../../api/http'
import { ChampTexte } from './ChampTexte'
import { age, dateFr } from './format'

/** Monté avec key={patientId} par le parent : changer de patient repart d'un état vide. */
export function DossierPatient({ patientId, peutDeclarerAllergie }: { patientId: string; peutDeclarerAllergie: boolean }) {
  const [patient, setPatient] = useState<PatientDetail | null>(null)
  const [erreurChargement, setErreurChargement] = useState<string | null>(null)

  useEffect(() => {
    let annule = false
    obtenirPatient(patientId)
      .then((p) => !annule && setPatient(p))
      .catch((err) => !annule && setErreurChargement(err instanceof ApiError ? err.message : 'Erreur de chargement.'))
    return () => {
      annule = true
    }
  }, [patientId])

  if (erreurChargement) return <section className="carte"><p role="alert" className="alerte">{erreurChargement}</p></section>
  if (!patient) return <section className="carte"><p>Chargement du dossier…</p></section>

  const allergiesVitales = patient.allergies.filter((a) => a.criticite === 'Vitale')

  return (
    <section className="carte" aria-labelledby="titre-dossier">
      <h2 id="titre-dossier">
        {patient.nom.toUpperCase()} {patient.prenom}
      </h2>
      <p className="identite">
        Né(e) le {dateFr(patient.dateNaissance)} · {age(patient.dateNaissance)} ans
      </p>

      {allergiesVitales.length > 0 && (
        <div className="bandeau-vital" role="note">
          ⚠ Allergie vitale : {allergiesVitales.map((a) => a.libelle).join(', ')}
        </div>
      )}

      <h3>Allergies</h3>
      {patient.allergies.length === 0 ? (
        <p className="vide">Aucune allergie déclarée.</p>
      ) : (
        <ul className="liste-allergies">
          {patient.allergies.map((a) => (
            <li key={a.id}>
              <span className={`badge badge-${a.criticite.toLowerCase()}`}>{libellesCriticite[a.criticite]}</span>
              {a.libelle}
            </li>
          ))}
        </ul>
      )}

      {peutDeclarerAllergie && (
        <FormulaireAllergie
          patientId={patient.id}
          onDeclaree={() => obtenirPatient(patient.id).then(setPatient)}
        />
      )}
    </section>
  )
}

function FormulaireAllergie({ patientId, onDeclaree }: { patientId: string; onDeclaree: () => void }) {
  const [libelle, setLibelle] = useState('')
  const [criticite, setCriticite] = useState<Criticite | ''>('')
  const [erreur, setErreur] = useState<ApiError | null>(null)
  const [envoi, setEnvoi] = useState(false)

  async function soumettre(e: FormEvent) {
    e.preventDefault()
    setEnvoi(true)
    setErreur(null)
    try {
      await declarerAllergie(patientId, { libelle, criticite })
      setLibelle('')
      setCriticite('')
      onDeclaree()
    } catch (err) {
      setErreur(err instanceof ApiError ? err : new ApiError(0, 'Le serveur ne répond pas.'))
    } finally {
      setEnvoi(false)
    }
  }

  const erreurCriticite = erreur?.erreursParChamp.criticite

  return (
    <form className="formulaire-allergie" onSubmit={soumettre} noValidate>
      <h3>Déclarer une allergie</h3>
      <ChampTexte label="Allergène" value={libelle} onChange={setLibelle} erreurs={erreur?.erreursParChamp.libelle} />
      <fieldset className="champ" aria-describedby={erreurCriticite ? 'criticite-erreur' : undefined}>
        <legend>Criticité</legend>
        <div className="choix-criticite">
          {(['Faible', 'Elevee', 'Vitale'] as const).map((c) => (
            <label key={c} className={`option badge-${c.toLowerCase()}`}>
              <input
                type="radio"
                name="criticite"
                value={c}
                checked={criticite === c}
                onChange={() => setCriticite(c)}
              />
              {libellesCriticite[c]}
            </label>
          ))}
        </div>
        {erreurCriticite && <p id="criticite-erreur" className="champ-erreur">{erreurCriticite.join(' ')}</p>}
      </fieldset>
      {erreur && Object.keys(erreur.erreursParChamp).length === 0 && (
        <p role="alert" className="alerte">{erreur.message}</p>
      )}
      <button type="submit" disabled={envoi}>{envoi ? 'Enregistrement…' : 'Ajouter l’allergie'}</button>
    </form>
  )
}
