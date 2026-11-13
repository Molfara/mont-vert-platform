import { useState } from 'react'
import { DossierPatient } from './features/dossier-patient/DossierPatient'
import { ListePatients } from './features/dossier-patient/ListePatients'
import { NouveauPatientForm } from './features/dossier-patient/NouveauPatientForm'

export default function App() {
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
        <button type="button" onClick={() => setCreation(true)}>+ Nouveau patient</button>
      </header>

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
            <DossierPatient key={selectionId} patientId={selectionId} />
          ) : (
            <section className="carte vide-selection">
              <p>Sélectionnez un patient dans la liste, ou créez un nouveau dossier.</p>
            </section>
          )}
        </div>
      </main>
    </>
  )
}
