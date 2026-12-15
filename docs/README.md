# Documentation — Mont Vert Platform

Copie des documents de conception (source d'origine : dossier `Mont Vert/` hors dépôt, version PDF incluse là-bas).
Toutes les données sont fictives (projet d'étude).

## conception/

| Document | Contenu |
|---|---|
| [dossier-architecture.md](conception/dossier-architecture.md) | Drivers, NFR, SLO, monolithe modulaire, C4 (niveaux 1–3), ADR, trade-offs, risques R1–R6 |
| [dossier-technique-et-operationnel.md](conception/dossier-technique-et-operationnel.md) | Note de cadrage, cahier des charges fonctionnel (F1–F8, user stories, RM1–RM7), cahier des charges technique (UML, MCD/MLD/MPD, sécurité, maintenance) |
| [contexte/projet-mont-vert.md](conception/contexte/projet-mont-vert.md) | Énoncé : la clinique, ses services, incidents, besoins exprimés |
| [contexte/dossier-technique-as-is.md](conception/contexte/dossier-technique-as-is.md) | Infrastructure existante (réseau, serveurs, AD, droits, sauvegardes) |

## adr/

- [ADR-002 — Langage principal (C#)](adr/ADR-002-langage-csharp.md)
- [ADR-003 — Base de données (PostgreSQL)](adr/ADR-003-base-de-donnees-postgresql.md)
- [ADR-004 — Communication inter-modules (hybride)](adr/ADR-004-communication-inter-modules.md)

Extraits du dossier d'architecture, section 8.

## securite/

- [matrice-acces-par-role.md](securite/matrice-acces-par-role.md) — **matrice RBAC** : section Dossier Patient validée et implémentée, le reste en proposition.
- [regles-acces-donnees-sante.md](securite/regles-acces-donnees-sante.md) — synthèse sourcée des règles d'accès, de traçabilité et d'authentification. Source des règles de la matrice.

## Écarts connus entre les documents et l'implémentation

Les documents datent de la conception ; le code a fait d'autres choix depuis :

| Sujet | Documents | Implémentation |
|---|---|---|
| Version .NET | .NET 8 | .NET 11 |
| Front-end | ASP.NET Core, « sans JavaScript séparé » | React + TypeScript (Vite) |
| Bus d'événements | Pattern outbox (CDC-T § 5.2) | Sans outbox (risque R5 accepté pour l'instant) |
| Modules | 8 métier + 3 transversaux (Soins, RH, Parc Auto, Support IT, Notifications…) | 5 métier + 2 transversaux, dont Consultation (absent des documents) |
| Schéma patient | `dossier_medical` (CDC-T § 6) | `dossier_patient` (ARCHI § 6.4, retenu dans le code) |
