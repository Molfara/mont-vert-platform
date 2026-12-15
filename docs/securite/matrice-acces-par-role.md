# Matrice d'accès par rôle (RBAC)

> **Statut :** section **Dossier Patient — VALIDÉE** le 2026-11-19 et implémentée.
> Toutes les autres sections restent des **PROPOSITIONS À VALIDER** : ne pas les implémenter.

Légende :
- **L** = lire · **É** = créer / modifier · **—** = aucun accès
- **[S]** = règle tirée des documents ([synthèse sourcée](regles-acces-donnees-sante.md)) · **[P]** = proposition, à confirmer ou corriger
- **[V]** = décision validée par l'utilisatrice

Principes (sourcés) : moindre privilège ; un compte = une personne ; tout accès aux données de santé est journalisé ;
un accès refusé est journalisé ; chaque module ne renvoie que les champs nécessaires au rôle.

## Rôles

Repris des groupes AD existants (`GG_*`, dossier technique AS-IS, annexe IT-5) + DPO.

| Rôle | Groupe AD | Remarque |
|---|---|---|
| Médecin | GG_Medecins | + attribut **Spécialité** (généraliste, cardiologue, chirurgien orthopédiste) |
| Infirmier | GG_Infirmiers | |
| Accueil | GG_Accueil | |
| Cuisine | GG_Cuisine | |
| Entretien | GG_Entretien | |
| RH | GG_RH | |
| Parc Auto | GG_ParcAuto | |
| DSI | GG_IT | |
| Direction | GG_Direction | |
| DPO | — (à créer) | |

## Matrice

### Dossier Patient — VALIDÉE

| Donnée | Médecin | Infirmier | Accueil | DSI | Cuisine | Autres rôles |
|---|---|---|---|---|---|---|
| Identité patient (nom, prénom, naissance) | L É [S] | L [S] | L É [S] | L [V] | nom seul, via Restauration [V] ¹ | — [V] |
| Allergies | L É [S] | L É [V] ² | L É [S] | L [V] | L, via Restauration [V] ¹ | — [V] |
| Prescriptions | L É [S] | L + accusé de réception [S] | — [P] | L [V] | — | — |
| Observations | L É [S] | L É [S] | — [P] | L [V] | — | — |

Permissions implémentées (module IdentiteAcces) :

| Permission | Rôles |
|---|---|
| `dossier-patient.patients.lire` | Médecin, Infirmier, Accueil, DSI |
| `dossier-patient.patients.creer` | Médecin, Accueil |
| `dossier-patient.allergies.lire` | Médecin, Infirmier, Accueil, DSI |
| `dossier-patient.allergies.declarer` | Médecin, Infirmier, Accueil |

### Spécialités médicales — RÈGLE VALIDÉE (2026-11-19)

Le rôle **Médecin** porte un attribut **Spécialité** : `generaliste`, `cardiologue`, `chirurgien-orthopediste`
(attribut du compte dans le fournisseur d'identité, claim `specialite`).

Le contenu médical se répartit en trois niveaux [V] :

| Niveau | Exemples | Lecture | Écriture / correction |
|---|---|---|---|
| **Données médicales générales** | allergies | tous les médecins (+ rôles autorisés ci-dessus) | **tout médecin**, quelle que soit sa spécialité |
| **Section de spécialité** | histoire de la maladie, comptes rendus, conclusions propres à la spécialité | tous les médecins | **médecins de la même spécialité** uniquement ; les autres spécialités lisent seulement |
| **Étapes et mesures** | tension, température, résultats d'analyses complémentaires | tous les médecins | saisie : médecins et infirmiers ; correction par le **médecin référent du rendez-vous**, ou par l'infirmier auteur lors d'un **examen planifié** |

- Un patient peut avoir **une section par spécialité** (jusqu'à trois) : un cardiologue peut ouvrir la section
  cardiologie d'un patient suivi jusque-là par un généraliste [V].
- Implémentation : attribut et claim `specialite` en place ; le contrôle par section sera appliqué avec le module
  **Consultation**, où ces données seront créées.

Précisions validées (2026-11-19) :
- **Médecin référent** = le médecin qui a reçu le patient lors du **rendez-vous en cours** [V].
  Les mesures d'une étape sont donc rattachées à un rendez-vous, et seul le médecin de ce rendez-vous les corrige.
- **Infirmier** : peut saisir tension, température et résultats d'analyses complémentaires [V].
  Correction : dans le cadre d'un **rendez-vous médical**, par le médecin référent ; dans le cadre d'un
  **examen planifié** (tournée infirmière), l'infirmier peut aussi corriger ses propres saisies [V].
- **Tout médecin a une spécialité et est rattaché à un service** de la clinique [V].
  Un compte médecin sans spécialité est donc une erreur de configuration : l'application refusera
  toute écriture dans une section de spécialité (refus par défaut).

### Admission

| Donnée | Accueil | Médecin | Infirmier | Entretien | Autres |
|---|---|---|---|---|---|
| Admission / séjour | L É [S] | L [P] | L [P] | — | — |
| Affectation de chambre | L É [S] | L [P] | L [P] | L [S] | — |
| File d'attente | L É [S] | — | — | — | — |

### Consultation

| Donnée | Médecin | Autres |
|---|---|---|
| Consultations | L É [P] ³ | — [P] |

### Restauration

| Donnée | Cuisine | Autres |
|---|---|---|
| Régimes, repas, stocks alimentaires | L É [S] | — [P] |

### Logistique

| Donnée | Entretien | Accueil | Autres |
|---|---|---|---|
| État des chambres (libre / occupée / à nettoyer) | L É [S] | L [S] | — [P] |

### Transversal

| Donnée | DSI | DPO | Autres |
|---|---|---|---|
| Comptes, rôles, habilitations | L É [S] | — [P] | — |
| Journal d'audit | L [S] | L [S] | — |

## Connexion (règle validée 2026-11-19)

- Identifiant = **adresse e-mail professionnelle** + mot de passe [V].
- Le compte porte le rôle et, pour un médecin, la spécialité : l'utilisateur ne choisit rien à la connexion [V].
- Comptes créés et rôles attribués par la **DSI** dans le fournisseur d'identité (F7.1) [S].
- MFA : demandé par l'utilisatrice **si le compte n'a pas été utilisé depuis plus d'une semaine** [V] —
  à arbitrer avec ARCHI § 9.2 / § 11 (« MFA obligatoire pour les données de santé ») ; non implémenté.

## Décisions

1. **Cuisine** — [V] voit **nom + chambre + allergies**, sans date de naissance ni reste du dossier.
   Pas d'accès direct au module Dossier Patient : ce sera une vue du module Restauration (à construire).
2. **Infirmier** — [V] peut déclarer une allergie (écart assumé avec CDC-F US-F3.1, qui ne cite qu'Accueil et Médecin).
3. **DSI** — [V] **lecture seule** du dossier patient (choix de l'utilisatrice ; écart avec le moindre privilège,
   chaque lecture devra être journalisée — F1.3). Administre les comptes et rôles dans Keycloak.

## Points encore ouverts

- **Consultation** — proposition : réservé aux médecins, la spécialité ne restreint pas l'accès en phase 1.
- **Direction, RH, Parc Auto** — proposition : aucun accès aux données patients.
- **Admission** pour Médecin / Infirmier (lecture) — proposition.
- **Accès d'urgence (« bris de glace »)** — non traité en phase 1.
