import { useEffect, useState } from 'react'
import { obtenirUtilisateur, peut, Permissions, type Utilisateur } from './api/identiteAcces'
import { DossierPatient } from './features/dossier-patient/DossierPatient'
import { ListePatients } from './features/dossier-patient/ListePatients'
import { NouveauPatientForm } from './features/dossier-patient/NouveauPatientForm'
import { BlocUtilisateur } from './features/identite-acces/BlocUtilisateur'
import { EcranConnexion } from './features/identite-acces/EcranConnexion'

export default function App() {
  // undefined = vérification en cours, null = pas de session
  const [utilisateur, setUtilisateur] = useState<Utilisateur | null | undefined>(undefined)
  const [erreurSession, setErreurSession] = useState(false)

  useEffect(() => {
    obtenirUtilisateur().then(setUtilisateur).catch(() => setErreurSession(true))
  }, [])

  if (erreurSession) return <main className="ecran-connexion"><p role="alert" className="alerte">Le serveur ne répond pas.</p></main>
  if (utilisateur === undefined) return <main className="ecran-connexion"><p>Chargement…</p></main>
  if (utilisateur === null) return <EcranConnexion />

  return <EspaceDossierPatient utilisateur={utilisateur} />
}

function EspaceDossierPatient({ utilisateur }: { utilisateur: Utilisateur }) {
  const [selectionId, setSelectionId] = useState<string | null>(null)
  const [creation, setCreation] = useState(false)
  const [version, setVersion] = useState(0)

  return (
    <>
      <header className="entete">
        <div>
          <p className="entete-clinique">Clinique du Mont Vert</p>
          <h1>Dossier patient</h1>
        </div>
        <div className="entete-actions">
          {peut(utilisateur, Permissions.CreerPatient) && (
            <button type="button" onClick={() => setCreation(true)}>+ Nouveau patient</button>
          )}
          <BlocUtilisateur utilisateur={utilisateur} />
        </div>
      </header>

      {!peut(utilisateur, Permissions.LirePatients) ? (
        <main className="mise-en-page-simple">
          <section className="carte">
            <p>Votre rôle n’a pas accès au dossier patient.</p>
          </section>
        </main>
      ) : (

      <main className="mise-en-page">
        <ListePatients selectionId={selectionId} onSelection={(id) => { setSelectionId(id); setCreation(false) }} version={version} />

        <div>
          {creation ? (
            <NouveauPatientForm
              onAnnuler={() => setCreation(false)}
              onCree={(p) => {
                setCreation(false)
                setVersion((v) => v + 1)
                setSelectionId(p.id)
              }}
            />
          ) : selectionId ? (
            <DossierPatient
              key={selectionId}
              patientId={selectionId}
              peutDeclarerAllergie={peut(utilisateur, Permissions.DeclarerAllergie)}
            />
          ) : (
            <section className="carte vide-selection">
              <p>Sélectionnez un patient dans la liste, ou créez un nouveau dossier.</p>
            </section>
          )}
        </div>
      </main>
      )}
    </>
  )
}
