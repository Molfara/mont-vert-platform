# Mont Vert Platform

Système d'information de la Clinique du Mont Vert — **monolithe modulaire**. Projet d'étude.

Documents de conception (référence pour le métier) — à lire **quand la tâche les concerne**, pas systématiquement :

- `docs/conception/` — dossier d'architecture (C4), cahiers des charges, parcours clinique
- `docs/adr/` — décisions d'architecture (ADR-003 données, ADR-004 communication, …)
- `docs/securite/` — matrice d'accès par rôle (section Dossier Patient **validée**, le reste en proposition)

## Stack

- Backend : C# / .NET 11, ASP.NET Core (minimal APIs, pas de contrôleurs), `backend/MontVert.slnx`
- Base : PostgreSQL 17 via Docker (`docker compose up -d`, port **5433** côté Mac)
- Identité : Keycloak 26 via Docker (port **8180**, realm `montvert`, `keycloak/montvert-realm.json`) — OIDC en mode BFF (cookie de session, aucun jeton dans le navigateur)
- Frontend : React + TypeScript (Vite), `frontend/`, proxy `/api` → `http://localhost:5299`
- Tests : xUnit + NetArchTest + Testcontainers

## Commandes

```bash
docker compose up -d                                   # PostgreSQL + Keycloak
cd backend && dotnet build && dotnet test              # build + tous les tests
cd backend && dotnet run --project src/Host/MontVert.Api --launch-profile http   # API sur :5299
cd frontend && npm run dev                             # UI sur :5173
cd frontend && npm run lint && npm run build           # vérification frontend (ESLint + tsc)
```

`dotnet build` traite les warnings comme des erreurs.
Une tâche n'est **finie** que si `dotnet test` passe (et la vérification frontend si le frontend a changé).

## Modules

| Module | Rôle | Peut dépendre de (Contracts uniquement) |
|---|---|---|
| DossierPatient | Source de vérité : patient, allergies, prescriptions, observations | IdentiteAcces, Audit |
| Admission | Accueil : admission, séjour, affectation de chambre, file d'attente | DossierPatient, IdentiteAcces, Audit |
| Consultation | Cabinet médical — généraliste, cardiologue, chirurgien orthopédiste | DossierPatient, IdentiteAcces, Audit |
| Restauration | Cuisine : régimes, repas, contrôle des allergies | DossierPatient, Admission, IdentiteAcces, Audit |
| Logistique | Entretien : état des chambres (libre / occupée / à nettoyer) | Admission, IdentiteAcces, Audit |
| IdentiteAcces | Transversal : authentification, rôles (RBAC) | — |
| Audit | Transversal : journal immuable des accès aux données de santé | — |

La spécialité du médecin est un **attribut** (rôle Médecin + Spécialité, claim `specialite`), pas un module.
Règle validée : données générales (allergies) modifiables par tout médecin ; section de spécialité modifiable
par les seuls médecins de cette spécialité ; mesures (saisies par médecin ou infirmier) corrigées uniquement
par le médecin du rendez-vous en cours (ou par l'infirmier auteur lors d'un examen planifié) ;
médecin sans spécialité = erreur de configuration, écriture refusée
(détail et questions ouvertes : `docs/securite/matrice-acces-par-role.md`). Contrôle par section : avec Consultation.

## Règles d'architecture (non négociables)

1. Chaque module = deux projets :
   - `MontVert.{Module}.Contracts` — **public** : interfaces de service, DTO, événements (`IntegrationEvent`).
   - `MontVert.{Module}.Core` — **tout en `internal`** sauf la classe `{Module}Module : IModule`.
2. Un module n'appelle un autre module **que via son projet Contracts**. Jamais de référence à un autre `*.Core`.
3. Les dépendances suivent le tableau ci-dessus, sans cycle. Pour ajouter une dépendance :
   **demander d'abord à l'utilisatrice**, puis mettre à jour ce tableau.
4. Communication (ADR-004) :
   - lecture synchrone → interface publiée dans Contracts (ex. `IDossierPatientService.GetAllergiesAsync`) ;
   - notification multi-consommateurs → événement via `IEventBus` (ex. `PatientAdmis`),
     handler `internal` dans le module consommateur.
5. Données (ADR-003) : un schéma PostgreSQL par module (`admission`, `dossier_patient`, …), un `DbContext` par module.
   **Jamais** de jointure SQL ni de requête vers le schéma d'un autre module.
6. Le schéma `audit` est en ajout seul : pas d'UPDATE ni de DELETE.
7. Endpoints d'un module : sous `/api/{module.Name}`, déclarés dans `MapEndpoints` du module.
8. Si un test d'architecture échoue, corriger la dépendance — **ne jamais modifier ou désactiver le test**.

## Événements

- Les handlers sont **idempotents** (un même événement reçu deux fois ne produit pas d'effet double).
- Bus in-process **sans outbox** (risque R5) : un événement peut être perdu si l'application s'arrête.
  Ne pas s'appuyer sur un événement pour une cohérence critique. Ne pas implémenter d'outbox sans demande explicite.

## Données de santé

- Données de test **uniquement fictives**. Aucune vraie donnée de santé dans le dépôt.
- Jamais de données de santé (nom + diagnostic, allergies, prescriptions…) dans les logs techniques.
- DTO minimaux : ne renvoyer que les champs nécessaires à l'écran ou au consommateur.
- Authentification et audit pas encore implémentés (F1.3) : **pas d'authentification « provisoire »** maison,
  laisser un `// TODO F1.3`.
- Règles d'accès : `docs/securite/matrice-acces-par-role.md`. N'implémenter que les sections **VALIDÉES** ;
  toute nouvelle permission ou attribution de rôle doit d'abord être validée par l'utilisatrice. Ne pas les inventer.
- Autorisation : chaque endpoint déclare `.RequireAuthorization(Permissions.{Module}.{Action})`
  (constantes dans `IdentiteAcces.Contracts`) ; l'attribution rôle → permissions vit **uniquement** dans
  `IdentiteAcces.Core/Autorisation/MatriceAcces.cs`. Sans `RequireAuthorization`, un endpoint exige
  quand même un utilisateur connecté (fallback policy). Les endpoints ne testent jamais un rôle directement.
- Pas de secrets dans le code ; la chaîne de connexion de dev est dans `appsettings.Development.json`.

## Conventions

- Vocabulaire métier en français (Patient, Sejour, Allergie, Chambre), code technique en anglais (Repository, Handler).
- Frontend : une feature par module dans `frontend/src/features/{module}/` ;
  appels API hors des composants (`features/{module}/api.ts`) ; règles métier côté backend, pas dupliquées dans l'UI.

## Façon de travailler

- Ne pas ajouter de dépendance NuGet ou npm sans me demander.
- Ne pas modifier de code hors du périmètre de la tâche.
- En fin de tâche : lister les tests non exécutés et les problèmes restants.
- Si la tâche change l'état du projet, mettre à jour la section « État actuel » ci-dessous.

## Migrations EF Core (une par module, dans `{Module}.Core/Infrastructure/Migrations`)

```bash
cd backend && dotnet ef migrations add <NomMigration> \
  --project src/Modules/<Module>/MontVert.<Module>.Core \
  --startup-project src/Host/MontVert.Api \
  --context <Module>DbContext --output-dir Infrastructure/Migrations
```

Les migrations sont appliquées au démarrage par `IModule.InitializeAsync`.
Chaque module garde sa table d'historique `__ef_migrations_history` dans son propre schéma — ne pas changer ce nom.
Ne jamais modifier une migration déjà appliquée : en créer une nouvelle.

## Tests

- `MontVert.ArchitectureTests` : frontières des modules (rapide, sans Docker).
- `MontVert.IntegrationTests` : API complète + PostgreSQL jetable via Testcontainers (**Docker doit tourner**).
  Chaque nouvelle fonctionnalité d'API arrive avec ses tests d'intégration (cas nominal + erreurs).

## État actuel

- **DossierPatient** : implémenté — patients (création, recherche, détail) et allergies (déclaration, anti-doublon,
  tri par criticité, événement `AllergieDeclaree`). Écran React dans `frontend/src/features/dossier-patient`.
- Autres modules : vides (`GET /api/{module}/status`).
- **IdentiteAcces** : connexion via Keycloak (`/api/identite-acces/connexion`, `/deconnexion`, `/moi`), rôles → permissions,
  endpoints Dossier Patient protégés. Comptes de test fictifs, mot de passe `montvert` : médecins `generaliste`, `cardiologue`, `orthopediste`
  (rôle `medecin` + attribut `specialite`) ; autres rôles : identifiant = rôle (`infirmier`, `accueil`, `cuisine`, `dsi`…).
  Connexion par identifiant **ou** e-mail professionnel (`cardiologue@montvert.test`…).
  Après `docker compose up --force-recreate keycloak` (nouvelles clés de signature), redémarrer l'API. Console Keycloak : http://localhost:8180 (admin / admin_dev).
  Tests d'intégration : schéma d'authentification de test (en-tête `X-Test-Roles`), Keycloak non requis.
- Pas encore de journal d'audit (F1.3), y compris pour les accès refusés.
- Bus d'événements sans outbox (R5).
- Npgsql pour EF Core 11 n'existe qu'en RC (nov. 2026) et impose EF Core = rc.3 :
  passer Npgsql, EF Core Design et l'outil dotnet-ef en stable **ensemble**.
