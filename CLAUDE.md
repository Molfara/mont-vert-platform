# Mont Vert Platform

Système d'information de la Clinique du Mont Vert — **monolithe modulaire**.
Projet d'étude. Les documents de conception (dossier d'architecture, cahiers des charges)
sont dans `/Users/missmo/Mont Vert/` ; ils font référence pour le métier.

## Stack

- Backend : C# / .NET 11, ASP.NET Core (minimal APIs), `backend/MontVert.slnx`
- Base : PostgreSQL 17 via Docker (`docker compose up -d`, port **5433** côté Mac)
- Frontend : React + TypeScript (Vite), `frontend/`, proxy `/api` → `http://localhost:5299`
- Tests : xUnit + NetArchTest (`backend/tests/MontVert.ArchitectureTests`)

## Commandes

```bash
docker compose up -d                                   # PostgreSQL
cd backend && dotnet build && dotnet test              # build + tests d'architecture
cd backend && dotnet run --project src/Host/MontVert.Api --launch-profile http   # API sur :5299
cd frontend && npm run dev                             # UI sur :5173
```

`dotnet build` traite les warnings comme des erreurs. Toujours lancer `dotnet test` avant de dire qu'une tâche est finie.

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

La spécialité du médecin est un **attribut** (rôle Médecin + Spécialité), pas un module.

## Règles d'architecture (non négociables)

1. Chaque module = deux projets :
   - `MontVert.{Module}.Contracts` — **public** : interfaces de service, DTO, événements (`IntegrationEvent`).
   - `MontVert.{Module}.Core` — **tout en `internal`** sauf la classe `{Module}Module : IModule`.
2. Un module n'appelle un autre module **que via son projet Contracts**. Jamais de référence à un autre `*.Core`.
3. Les dépendances suivent le tableau ci-dessus, sans cycle. Pour ajouter une dépendance, mettre à jour ce tableau
   **et** demander d'abord à l'utilisatrice.
4. Communication (ADR-004) :
   - lecture synchrone → interface publiée dans Contracts (ex. `IDossierPatientService.GetAllergiesAsync`) ;
   - notification multi-consommateurs → événement publié via `IEventBus` (ex. `PatientAdmis`), handler `internal` dans le module consommateur.
5. Données (ADR-003) : un schéma PostgreSQL par module (`admission`, `dossier_patient`, …), un `DbContext` par module.
   **Jamais** de jointure SQL ni de requête vers le schéma d'un autre module.
6. Le schéma `audit` est en ajout seul : pas d'UPDATE ni de DELETE.
7. Endpoints d'un module : sous `/api/{module.Name}`, déclarés dans `MapEndpoints` du module.
8. Si un test d'architecture échoue, corriger la dépendance — **ne jamais modifier ou désactiver le test** pour le faire passer.

## Conventions

- Vocabulaire métier en français (Patient, Sejour, Allergie, Chambre), code technique en anglais (Repository, Handler).
- Données de test uniquement fictives. Aucune vraie donnée de santé dans le dépôt.
- Pas de secrets dans le code ; la chaîne de connexion de dev est dans `appsettings.Development.json`.

## Migrations EF Core (une par module, dans `{Module}.Core/Infrastructure/Migrations`)

```bash
cd backend && dotnet ef migrations add <NomMigration> \
  --project src/Modules/<Module>/MontVert.<Module>.Core \
  --startup-project src/Host/MontVert.Api \
  --context <Module>DbContext --output-dir Infrastructure/Migrations
```

Les migrations sont appliquées au démarrage par `IModule.InitializeAsync`.
Chaque module garde sa table d'historique `__ef_migrations_history` dans son propre schéma.

## Tests

- `MontVert.ArchitectureTests` : frontières des modules (rapide, sans Docker).
- `MontVert.IntegrationTests` : API complète + PostgreSQL jetable via Testcontainers (**Docker doit tourner**).
  Chaque nouvelle fonctionnalité d'API arrive avec ses tests d'intégration (cas nominal + erreurs).

## État actuel

- **DossierPatient** : implémenté — patients (création, recherche, détail) et allergies (déclaration, anti-doublon,
  tri par criticité, événement `AllergieDeclaree`). Écran React dans `frontend/src/features/dossier-patient`.
- Autres modules : vides (`GET /api/{module}/status`).
- Pas encore d'authentification ni de journal d'audit (TODO F1.3 dans les endpoints).
- Bus d'événements in-process **sans outbox** (TODO risque R5).
- Npgsql pour EF Core 11 n'existe qu'en RC (nov. 2026) et impose EF Core = rc.3 :
  passer Npgsql, EF Core Design et l'outil dotnet-ef en stable **ensemble**.
