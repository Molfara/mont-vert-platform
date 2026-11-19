# Règles d'accès aux données de santé

> **Statut : BROUILLON — NON ACTIF.** Ces règles ne sont pas encore validées : ne pas les implémenter.

> Synthèse des règles **déjà écrites** dans les documents de conception, regroupées pour le développement.
> Chaque règle renvoie à sa source ; en cas d'écart, **la source fait foi**.
> Ce document n'ajoute aucune règle. Ce qui n'est pas défini est listé en fin de document — ne pas l'inventer.

Abréviations des sources :
- **CDC-F** / **CDC-T** — [Dossier technique et opérationnel](../conception/dossier-technique-et-operationnel.md), parties II (cahier des charges fonctionnel) et III (technique)
- **ARCHI** — [Dossier d'architecture](../conception/dossier-architecture.md)
- **ADR-003** — [Choix de la base de données](../adr/ADR-003-base-de-donnees-postgresql.md)

## 1. Qui voit quoi dans le dossier patient

| Rôle | Accès | Source |
|---|---|---|
| Médecin | Lecture / écriture complète du dossier | CDC-F US-F3.3 ; CDC-T F3.3 |
| Infirmier | Soins et observations ; ajout d'observations | CDC-F US-F3.3 ; CDC-T F3.3 |
| Accueil | Admission et allergies | CDC-F US-F3.3 ; CDC-T F3.3 |
| Cuisine | Allergies **uniquement**, en accès direct, **sans le reste du dossier** | CDC-T § 4.3 (note du diagramme de classes) |
| Médecin cardiologue | Écran d'aide au diagnostic IA (F5.3), uniquement si le module est activé | CDC-T F5.3 ; RM7 |

Principe : **moindre privilège** — chaque rôle ne voit que les champs nécessaires à sa fonction (CDC-T F3.3).
Le filtrage selon le rôle s'applique au contenu retourné par `GET /patients/{id}/dossier` (CDC-T F3.3).

## 2. Accès refusé

- Un accès hors habilitation est **refusé et journalisé** (CDC-F US-F3.3 ; CDC-T F3.3).
- Recherche : les résultats sont limités aux éléments autorisés ; un accès non autorisé renvoie une liste vide,
  **sans divulguer l'existence** de l'élément (CDC-T F4.2 — énoncé pour la GED).

## 3. Traçabilité (F1.3)

- **Tout accès** aux données patients est tracé et chiffré (RM4) — 100 % des accès journalisés (CDC-F § 10).
- Chaque consultation du dossier est tracée (CDC-F US-F3.3).
- Si la publication de l'événement d'audit échoue, **l'action métier est bloquée** : l'audit n'est pas optionnel (CDC-T F1.3).
- Rétention des journaux : **12 mois minimum** (ARCHI § 3 ; CDC-F § 10).
- Schéma `audit` : écriture depuis tous les modules, lecture réservée à l'administration et au DPO,
  **aucune modification ni suppression** — garanti par les permissions PostgreSQL (ADR-003 ; ARCHI § 6.4).
- Consultation des journaux : DSI / DPO via `GET /audit/logs` (CDC-T F1.3, § 2.1).

## 4. Identité et authentification

- **0 compte générique** : toute action sous identité nominative ; un compte = une personne physique (RM5 ; CDC-F US-F1.1).
- Droits déterminés par le rôle métier (CDC-F US-F1.1).
- MFA obligatoire pour tout accès administrateur, VPN et messagerie externe (CDC-T F1.2).
- MFA différencié selon la sensibilité : justifié pour les données médicales et RH ; authentification simple
  suffisante pour Logistique et Parc Auto (ARCHI § 9.2).

## 5. Chiffrement

- Données de santé chiffrées au repos (CDC-T F1.3) ; TLS 1.3 exclusivement en transit (CDC-F § 10).
- `patients.ins` : chiffré applicativement avant écriture ; l'unicité porte sur la valeur chiffrée (CDC-T § 6.4).

## 6. Non défini dans les documents — à trancher par l'utilisatrice

- Accès des rôles **Entretien, RH, Parc Auto, Direction** aux données patients : non précisé.
- Granularité exacte des champs visibles par l'Accueil et l'Infirmier (ex. prescriptions pour l'Accueil) : non précisée.
- Droits des patients (accès, rectification, effacement) : « pas encore formalisés » (CDC-T § 8.2).
- Accès en urgence (« bris de glace ») : non traité.
