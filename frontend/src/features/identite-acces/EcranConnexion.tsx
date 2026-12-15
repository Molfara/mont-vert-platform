import { urlConnexion } from '../../api/identiteAcces'

export function EcranConnexion() {
  return (
    <main className="ecran-connexion">
      <section className="carte">
        <img src="/logo-mont-vert.svg" alt="Clinique du Mont Vert" className="logo-connexion" />
        <h1>Dossier patient</h1>
        <p>Connectez-vous avec votre compte professionnel pour accéder aux dossiers.</p>
        {/* Navigation complète (pas fetch) : le serveur redirige vers le fournisseur d'identité. */}
        <a className="bouton" href={urlConnexion}>Se connecter</a>
      </section>
    </main>
  )
}
