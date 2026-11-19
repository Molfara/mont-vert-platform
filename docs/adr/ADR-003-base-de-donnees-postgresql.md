> Extrait du [Dossier d'architecture](../conception/dossier-architecture.md), section 8. La source fait foi.

# ADR-003 — Choix de la base de données principale

Statut : Proposé Date : 2026-05-05 Auteurs : Irina Spiglazova Relecteurs : Équipe Architecture, Équipe DevOps, Équipe Backend

#### Contexte et problème

Le SI de la Clinique du Mont Vert est en cours de conception sous la forme d'un monolithe modulaire avec des frontières strictes entre tous les modules. La clinique traite deux catégories de données sensibles au sens du RGPD : les données de santé des patients (article 9) et les données personnelles du personnel. Ces données imposent des exigences spécifiques que la base de données doit supporter nativement : contrôle d'accès fin par rôle, journalisation immuable de toutes les opérations, capacité d'export et de suppression complète des données d'un patient sur demande dans un délai de 72 heures. La solution retenue doit être fiable, disponible 24/7 et compatible avec les contraintes budgétaires de la phase 1.

#### Décision drivers

- Supporter nativement la séparation des données entre modules au niveau de la base, indépendamment de la discipline des développeurs
- Respecter les exigences RGPD : journalisation immuable, export et suppression des données patient
- Maintenir une complexité adaptée à une équipe IT restreinte
- Respecter les contraintes budgétaires

#### Options considérées

#### Option 1 : SQL Server

_Avantages :_ intégration native avec l'écosystème Microsoft et C# (ADR-001), technologie déjà présente dans l'infrastructure existante (MV-SQL01). _Inconvénients :_ coût de licence élevé, consomme une part significative du budget phase 1.

#### Option 2 : MongoDB

_Avantages :_ flexibilité du modèle de données, adapté aux documents non structurés. _Inconvénients :_ les données de la clinique sont relationnelles par nature (patients, allergies, prescriptions, chambres) ; pas de mécanisme natif pour isoler les données entre modules au niveau de la base — la séparation repose uniquement sur des conventions de nommage.

#### Option 3 : PostgreSQL

_Avantages :_ isolation native des données par module au niveau de la base, row-level security pour le contrôle d'accès fin, gratuit et open source, écosystème mature, bonne intégration avec C# via Entity Framework Core.

_Inconvénients :_ rupture partielle avec SQL Server déjà présent dans l'infrastructure existante ; profils DBA (Database Administrator) PostgreSQL moins courants que SQL Server dans l'écosystème Microsoft.

#### Décision

Nous adoptons **PostgreSQL** comme base de données principale. Chaque module métier possède son propre schéma PostgreSQL. Aucun module n'accède directement aux tables d'un autre — toute lecture inter-modules passe par l'interface publique du module propriétaire. Le schéma `audit` est soumis à une contrainte d'immutabilité garantie par les permissions PostgreSQL : écriture autorisée depuis tous les modules, lecture réservée à l'administration et au DPO (Data Protection Officer), suppression interdite.

#### Conséquences

#### Positives:

- Isolation des données par module appliquée au niveau de la base, cohérente avec les frontières C# définies dans ADR-002
- Transactions ACID garantissant la cohérence des opérations critiques inter-modules (ex. admission → affectation chambre → annonce restauration)
- Conformité RGPD facilitée par le row-level security et le schéma `audit` immuable
- Coût zéro en licences, compatible avec le budget phase 1

#### Négatives:

- Coexistence temporaire avec SQL Server existant (MV-SQL01) pendant la migration progressive
- Nécessité de former ou recruter sur PostgreSQL plutôt que SQL Server

#### Actions requises

- Définir les schémas PostgreSQL par module en cohérence avec les bounded contexts
- Configurer les permissions par schéma (row-level security, rôles de lecture/écriture par

   - module)

- Planifier la migration progressive des données depuis SQL Server (Planif-INF, Stock-Cuisine, ParcAuto)
- Mettre en place la stratégie de sauvegarde conforme aux SLO : RPO (Recovery Point Objective) ≤ 4h, RTO (Recovery Time Objective) ≤ 4h

#### Liens

ADR-002 – Choix du langage principal (C#) ADR-004 – Choix du style de communication inter-modules (REST vs Events)

