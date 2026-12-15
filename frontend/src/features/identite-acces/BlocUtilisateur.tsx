import { libellesRoles, libellesSpecialites, urlDeconnexion, type Utilisateur } from '../../api/identiteAcces'

export function BlocUtilisateur({ utilisateur }: { utilisateur: Utilisateur }) {
  const roles = utilisateur.roles.map((r) => libellesRoles[r] ?? r).join(', ')
  const specialite = utilisateur.specialite ? libellesSpecialites[utilisateur.specialite] ?? utilisateur.specialite : null
  return (
    <div className="bloc-utilisateur">
      <p>
        <span className="utilisateur-nom">{utilisateur.nom}</span>
        <span className="utilisateur-role">
          {roles || 'Aucun rôle'}
          {specialite && ` · ${specialite}`}
        </span>
      </p>
      {/* Formulaire POST : la déconnexion redirige aussi vers Keycloak pour fermer sa session. */}
      <form method="post" action={urlDeconnexion}>
        <button type="submit" className="secondaire">Se déconnecter</button>
      </form>
    </div>
  )
}
