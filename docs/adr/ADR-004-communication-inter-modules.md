> Extrait du [Dossier d'architecture](../conception/dossier-architecture.md), section 8. La source fait foi.

# ADR-004 — Choix du style de communication inter-modules

Statut : Proposé Date : 2026-05-05 Auteurs: Irina Spiglazova Relecteurs : Équipe Architecture, Équipe DevOps, Équipe Backend

#### Contexte et problème

Le SI de la Clinique du Mont Vert est en cours de conception sous la forme d'un monolithe modulaire. Les modules métier doivent communiquer entre eux — par exemple, lorsqu'un patient est admis, les modules Logistique et Restauration doivent en être informés. Le choix du style de communication conditionne directement le niveau de couplage entre modules, la lisibilité du code et la capacité de l'équipe à maintenir le système sur le long terme. Un mauvais choix à ce stade peut conduire à une dérive vers un monolithe non modulaire, où les modules se connaissent mutuellement et créent des dépendances difficiles à démêler.

#### Décision drivers

- Maintenir un faible couplage entre modules — un module ne doit pas dépendre de l'implémentation d'un autre
- Garantir la propagation des événements métier critiques dans les délais définis par les SLO
- Adapter la complexité à la taille et aux compétences de l'équipe IT
- Garantir la lisibilité et la maintenabilité du code sur 10+ ans

#### Options considérées

#### Option 1 : REST (appels synchrones entre modules)

_Avantages :_ simple à implémenter et à déboguer, flux d'exécution linéaire et facile à suivre, bien maîtrisé par la majorité des développeurs.

_Inconvénients :_ le module appelant doit connaître l'existence du module appelé, ce qui crée un couplage direct ; si le module cible est lent ou indisponible, l'appelant est bloqué.

#### Option 2 : Events (communication asynchrone par événements)

_Avantages :_ le module émetteur ne connaît pas ses consommateurs — il publie un événement et continue ; facilement extensible (ajouter un nouveau consommateur sans modifier l'émetteur).

_Inconvénients :_ flux d'exécution moins lisible, débogage plus difficile, complexité accrue pour une équipe restreinte.

#### Option 3 : Approche hybride

Appels synchrones pour les opérations nécessitant une réponse immédiate (lecture d'une donnée, vérification d'une règle métier) ; événements pour les notifications qui ne nécessitent pas de réponse (admission d'un patient, libération d'une chambre).

#### Décision

Nous adoptons une **approche hybride** comme style de communication inter-modules. Les appels synchrones sont utilisés lorsqu'un module a besoin d'une réponse immédiate pour poursuivre son traitement — par exemple, `DossierPatientModule.getAllergies(patientId)` appelé par le module Restauration. Les événements sont utilisés pour les notifications à destination de plusieurs modules — par exemple, l'événement `PatientAdmis` publié par le module Admission et consommé indépendamment par Logistique et Restauration.

Ce choix correspond au niveau de maturité de l'équipe et à la nature des flux métier identifiés.

#### Conséquences

#### Positives :

- ➔ Faible couplage sur les flux de notification : le module Admission ne connaît pas Logistique ni Restauration
- ➔ Simplicité préservée pour les lectures inter-modules via des appels synchrones directs
- ➔ Extensibilité : un nouveau module peut s'abonner à un événement existant sans modifier le code de l'émetteur

#### Négatives :

- ➔ Deux styles de communication à maîtriser et à documenter
- ➔ Risque de mauvaise classification : utiliser des événements là où un appel synchrone serait plus lisible, et inversement
- ➔ Nécessité de définir et de documenter les règles de choix entre les deux styles

#### Actions requises

- ➔ Définir la liste des événements métier (PatientAdmis, ChambreLibérée, PrescriptionCréée, etc.)
- ➔ Documenter la règle de choix : synchrone pour les lectures, événements pour les notifications multi-consommateurs
- ➔ Implémenter un bus d'événements interne léger (in-process, sans broker externe)
- ➔ Mettre en place des tests d'intégration sur les flux inter-modules

#### Liens

ADR-002 – Choix du langage principal (C#) ADR-003 – Choix de la base de données principale (PostgreSQL)

