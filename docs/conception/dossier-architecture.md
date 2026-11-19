# Dossier d'architecture « Monolithe modulaire »

Clinique du Mont Vert — _Iryna Spyhlazova_

![](images/doc.pdf-0001-02.png)

## Table des matières

- 1\. Introduction et contexte
- 2\. Drivers d’architecture
- 3\. Exigances fonctionnelles et non fonctionnelles
- 4\. SLI, SLO, SLA
- 5\. Approche de conception (Présentation du style)
- 6\. Discription de l’architecture retenue (Application du style au SI Mont Vert)
- 7\. Modélisation avec le C4
- 8\. Décisions architecturales
- 9\. Analyse critique et trade-offs
- 10\. Analyse par parties : technique, normes, audit, budget
- 11\. Sécurité, conformité, cloud, IA, sobriété
- 12\. Analyse des risques architecturaux
- 13\. Révision et audit de lʼarchitecture

## 1. Introduction et contexte

#### Domaine métier

La Clinique du Mont Vert est un établissement privé de santé spécialisé en médecine générale, chirurgie orthopédique et cardiologie. Elle emploie 250 salariés, accueille environ 350 patients par semaine sur 180 lits et fonctionne sans interruption, 24h/24 et 7j/7.

#### Problème à résoudre

Le système d'information actuel est fragmenté : chaque service opère avec ses propres outils (Excel, Access, cahiers papier, emails), sans base commune. Cette organisation génère des erreurs à fort impact — allergies mal transmises, prescriptions envoyées à la mauvaise infirmière, chambres mal affectées — et expose la clinique à des risques réglementaires sérieux (non-conformité RGPD, cybersécurité insuffisante signalée par l'ARS). La direction a fixé une échéance au 1er janvier 2027 pour déployer un nouveau SI avec un budget de 200 000 € pour la phase 1.

#### Périmètre du système

Le nouveau SI couvre l'ensemble des fonctions métier de la clinique : admissions, soins, planification, restauration, ressources humaines, entretien, parc automobile et support informatique.

#### Acteurs principaux

Médecins, infirmiers, personnel d'accueil, agents de cuisine, RH, entretien, parc auto, équipe IT et direction générale.

#### Hypothèses retenues

Le système est conçu pour un usage interne uniquement. Le volume d'utilisateurs simultanés est estimé à 50–80 sessions en pic. Le personnel présente des niveaux de compétence numérique très hétérogènes.

#### Contraintes connues et trade-offs

Budget limité à 200 000 € (phase 1), disponibilité 24/7 obligatoire, conformité RGPD sur données médicales et RH, infrastructure existante vieillissante à intégrer progressivement, niveau d'expertise IT interne modeste.

## 2. Drivers d’architecture

|Type de driver|Sa discription|Son impact sur les choix architecturaux|Son niveau de priorité|
|---|---|---|---|
|Réglementaires|Conformité au RGPD et aux recommandations de l’ARS en matière de cybersécurité — les données patients sont des données de santé, ce qui impose chiffrement, contrôle des accès et traçabilité.|Nécessité de mécanismes d’authentification forte (MFA), de journalisation des accès et d’un encadrement strict du stockage des données.|priorité élevée|
|Opérationnels|Disponibilité 24/7 — la clinique fonctionne en continu.|Besoin d’une haute disponibilité, de mécanismes de redondance et d’objectifs de reprise réduits.|priorité élevée|
|Financiers|Budget de 200 000 € pour la phase 1, délais contraints — mise en service en janvier 2027.|Nécessité d’optimiser les coûts (licences, infrastructure) et de privilégier une approche progressive de mise en œuvre.|priorité élevée|
|Organisationnels|Niveaux de maîtrise numérique très hétérogènes.|Interfaces simples et accessibles, avec des parcours utilisateurs optimisés pour les tâches fréquentes.|priorité moyenne|
|Métier|Manque de synchronisation entre services.|Besoin d’une meilleure cohérence des données et d’une circulation fluide de l’information entre les différents acteurs.|priorité moyenne|
|Techniques|Dette technique importante (Exchange 2013, AD sous Windows Server 2012 R2, bases Access locales).|Nécessité d’une stratégie de modernisation progressive, sans interruption majeure de service.|priorité moyenne|
|Opérationnels|Maintenabilité sur le long terme (10+ ans).|Importance de la lisibilité, de la documentation et de la structuration du système.|priorité moyenne|

## 3. Exigances fonctionnelles et non fonctionnelles

1. **Disponibilité:** le système doit être disponible 24/7 avec un RTO ≤ 4h et un RPO ≤ 1h, la clinique ne fermant jamais.
2. **Sécurité:** l'accès aux données doit être strictement limité selon le rôle de l'utilisateur ; les données les plus sensibles (données médicales, données RH) doivent bénéficier d'une protection renforcée.
3. **Traçabilité:** toute modification de données patients doit être journalisée (identifiant utilisateur, horodatage, type d'opération) et conservée au minimum 12 moins.
4. **Cohérence des données:** une information saisie par un service (ex. allergie à l'admission) doit être disponible pour les autres services concernés dans un délai maximum de 30 secondes.
5. **Ergonomie:** les opérations courantes doivent être réalisables sans formation technique préalable, en un nombre minimal d'étapes.
6. **Maintenabilité:** l'architecture doit permettre l'évolution ou l'extension du système sans impact majeur sur les parties non concernées ; les décisions structurantes doivent être documentées.
7. **Conformité RGPD:** le système doit permettre l'export ou la suppression de l'ensemble des données d'un patient dans un délai de 72 heures.

## 4. SLI, SLO, SLA

|Domaine|SLI|SLO|SLA|
|---|---|---|---|
|**Disponibilité du SI (contrainte critique : 24/7, clinique ne ferme jamais)**|% du temps où le SI central est accessible et opérationnel (mesuré par monitoring toutes les minutes)|≥ 99.9% de disponibilité mensuelle → max ~43 min de downtime/mois|≥ 99.5% garanti contractuellement avec le prestataire → compensation si dépassé|
|**Temps de réponse des fonctions critiques (admissions, dossiers patients)**|Temps de chargement d'un dossier patient ou d'une page d'admission (p95)|p95 < 2 secondes en conditions normales|p95 < 5 secondes garanti ; au-delà = incident de niveau P2|
|**Cohérence des données entre services métier**|% d'événements métier (admission, libération de chambre, prescription) correctement propagés à tous les services concernés dans un délai défini|≥ 99% de propagations correctes dans un délai ≤ 15 minutes après l'événement déclencheur|≥ 98% — tout échec de propagation déclenche une alerte automatique vers le responsable du service concerné|
|**Sécurité / conformité RGPD (obligations légales pour tout SI traitant des données de santé)**|% d'accès aux données de santé enregistrés dans le journal d'audit / % de demandes d'accès patient traitées dans les délais légaux|100% des accès aux données de santé journalisés en temps réel ; toute demande d'accès patient traitée dans un délai ≤ 30 jours (délai légal RGPD)|Tout incident touchant des données de santé notifié à la DG et au DPO dans les 30 minutes ; notification CNIL déclenchée automatiquement si l'incident est confirmé (obligation légale : 72h)|

## 5. Approche de conception (Présentation du style)

Compte tenu :

- de la forte fragmentation actuelle du système d’information (multiplicité d’outils, absence de base commune)
- des exigences critiques de disponibilité 24/7 et de conformité réglementaire (RGPD, données de santé)
- des contraintes budgétaires et organisationnelles (équipe IT limitée, budget de 200 000 €)

Une architecture distribuée de type microservices introduirait une complexité opérationnelle disproportionnée (gestion réseau, orchestration, monitoring distribué, etc.).

À l’inverse, un monolithe classique risquerait de reproduire les problèmes actuels de couplage fort et de manque de maintenabilité.

Pour ces raisons, nous retenons une architecture de monolithe modulaire (Modular Monolith Architecture), qui permet de concilier simplicité opérationnelle et structuration forte du domaine métier.

### 5.1. Définition de Modular Monolith Architecture

L'architecture monolithique modulaire (MMA) est une approche hybride positionnée entre le monolithe traditionnel et les microservices. De par sa nature hybride, elle combine la simplicité opérationnelle du monolithe avec la modularité, la maintenabilité, la séparation des responsabilités, une meilleure scalabilité et des cycles de déploiement plus rapides, qualités généralement associées aux microservices. Dans le même temps, la MMA permet aux équipes d'éviter les complexités liées aux systèmes distribués des microservices. Cela est rendu possible en organisant le code source comme une unité déployable unique, composée de modules bien définis, faiblement couplés et fortement cohésifs. Contrairement aux microservices, ses frontières sont logiques (au sein d'un même processus) et non physiques (à

travers un réseau). Cette nature hybride positionne la MMA comme une architecture intermédiaire — soit comme solution pérenne, soit comme étape de transition maîtrisée.

![](images/doc.pdf-0007-01.png)

La MMA emprunte ses frontières de modules au Domain-Driven Design (DDD). Le DDD est une approche de développement logiciel qui aide les équipes à gérer la complexité des grands domaines métier. Plutôt que de tenter de modéliser l'ensemble du domaine d'un seul coup, celui-ci est découpé en zones plus restreintes et ciblées appelées contextes délimités (bounded contexts) — chacun pris en charge par une petite équipe indépendante, avec ses propres interfaces et responsabilités. Cela réduit les dépendances entre équipes et facilite la coordination.

La principale difficulté réside dans la répartition des responsabilités entre contextes — une erreur commise tôt implique un refactoring coûteux pour réparer ce que l'on appelle une « grosse boule de boue » (big ball of mud). C'est pourquoi la maîtrise du DDD est essentielle pour construire un monolithe modulaire ou pour migrer ultérieurement vers des microservices, où les contextes délimités deviennent les modules.

### 5.2. Caractéristiques

![](images/doc.pdf-0007-05.png)

#### L'organisation du code

#### 1. Les frontières des modules

Pour définir les frontières d'un module, nous nous appuyons sur la notion de domaines métier — c'est-à-dire les fonctions métier — plutôt que de reproduire mécaniquement le découpage organisationnel de l'entreprise en départements. Chaque module doit être responsable d'une tâche précise. À l'intérieur d'un module, les éléments présentent une forte cohésion (high cohesion). Dans le même temps, nous cherchons à minimiser les dépendances entre modules — c'est le principe du couplage faible (loose coupling). Moins les différentes parties de l'application dépendent les unes des autres, mieux c'est.

#### 2. L'encapsulation

Le contenu interne d'un module est son affaire propre. Au niveau des classes, cela est garanti par les champs privés et le contrôle d'accès. Au niveau du module, cela passe par les abstractions (interfaces) et le patron de conception Facade, qui constitue l'unique point d'entrée public vers le module.

#### 3. Les contrats

La communication entre modules s'effectue exclusivement via des interfaces publiques (API, commandes, événements).

#### 4. Les tests comme filet de sécurité

Sans tests solides, notamment des tests d'intégration aux points de jonction entre modules, les frontières s'effacent progressivement. Les tests architecturaux sont encore plus efficaces à cet égard (ArchUnit).

#### Exemple

Supposons que notre application soit une boutique en ligne avec trois domaines : Users, Products et Orders. Examinons deux approches de construction d'un monolithe modulaire.

#### 1. Structure par paquets (package-based)

```text
.
├── pom.xml
└── src
    └── main
        ├── java
            └── org
                └── kit
                    └── example
                        ├── ModularMonolithApplication.java
                        ├── orders
                        │   ├── api
                        │   ├── controller
                        │   ├── persistent
                        │   └── service
                        ├── products
                        │   ├── api
                        │   ├── controller
                        │   ├── persistent
                        │   └── service
                        └── users
                            ├── api
                            ├── controller
                            ├── persistent
                            └── service
```

Tous les modules se trouvent dans un même projet Maven, séparés uniquement par des paquets. L'encapsulation est ici conventionnelle : rien dans le système de build n'empêche une classe de orders/service d'importer directement quelque chose depuis users/persistent . La protection repose exclusivement sur la discipline de l'équipe et la revue de code. Le dossier api à l'intérieur de chaque module constitue bien la Facade recommandée, mais le compilateur ne le vérifie pas. Il est donc nécessaire d'ajouter des tests à la compilation pour détecter toute violation des frontières entre modules.

#### 2. Maven multi-module

```text
.
├── pom.xml
├── orders
│   ├── pom.xml
│   └── src
│       └── main
│           └── java
│               ├── api
│               ├── controller
│               ├── persistent
│               └── service
├── products
│   ├── pom.xml
│   └── src
│       └── main
│           └── java
│               ├── api
│               ├── controller
│               ├── persistent
│               └── service
├── src
│   └── main
│       └── java
│           └── org
│               └── kit
│                   └── example
│                       └── ModularMonolithApplication.java
└── users
    ├── pom.xml
    └── src
        └── main
            └── java
                ├── api
                ├── controller
                ├── persistent
                └── service
```

Dans ce cas, chaque module est un artefact Maven distinct avec son propre pom.xml . L'encapsulation est ici structurelle : si orders a besoin de quelque chose provenant de users , il doit déclarer explicitement cette dépendance dans son pom.xml , et ne voit que ce que users expose publiquement. Il ne s'agit plus d'une convention, mais d'une contrainte imposée au niveau du système de build.

#### L’organosation des données

L'organisation des données dans un monolithe modulaire repose sur un principe central : chaque module possède ses propres données et n'y accède pas directement depuis un autre module.

L'antipattern consiste à avoir une base commune sans séparation — tous les modules lisent et écrivent dans les mêmes tables, ce qui crée une dépendance cachée : modifier une table casse plusieurs modules à la fois.

```text
DB: shop
├── users
├── products
└── orders
```

Le pattern recommandé est une base unique avec des schémas séparés par module.

```text
DB: shop
├── schema: users
│   └── accounts
├── schema: products
│   └── catalog
└── schema: orders
    ├── orders
    └── order_items
```

Quand orders a besoin du nom d'un utilisateur, il stocke uniquement user_id et appelle UsersModule.getUserSummary() au moment de l'affichage.

#### Règles de dépendances

Les dépendances entre modules doivent être unidirectionnelles et explicites.

Par exemple : orders peut dépendre de users — un module connaît l'existence d'un autre et peut appeler son API, mais users ne doit pas connaître l'existence de orders .

Visuellement, cela se représente comme un graphe sans cycles :

```text
users ← orders → products
```

## 6. Description de l'architecture retenue appliquée à la Clinique du Mont Vert

### 6.1. Principes de découpage modulaire

Le découpage en modules ne suit pas l'organigramme de la clinique. Un département n'est pas un module. Le critère de découpage est la **responsabilité fonctionnelle** : chaque module prend en charge un ensemble cohérent de règles métier, possède ses propres données et expose une interface publique stable vers les autres modules.

Cette distinction est fondamentale. Par exemple, la gestion des allergies d'un patient n'appartient ni à l'Accueil, ni à la Cuisine — elle appartient au **dossier patient**, et les deux services y accèdent via l'interface du module concerné.

### 6.2. Modules identifiés

#### Modules métier

#### Module Admission

Responsabilité : enregistrement du patient à son arrivée, affectation d'une chambre, création du dossier de séjour, gestion de la file d'attente. C'est le point d'entrée de tous les flux métier liés à un patient. Lors d'une admission, ce module publie un événement interne qui déclenche les actions dans les modules Dossier Patient, Restauration et Logistique.

#### Module Dossier Patient

Responsabilité : gestion centralisée des données médicales — historique, allergies, prescriptions, résultats d'examens. Ce module est la source de vérité pour toute information relative à un patient. Il ne connaît pas les autres modules : c'est aux autres de l'interroger via son interface publique (`PatientModule.getPatientSummary()`, `PatientModule.getAllergies()`).

#### Module Soins

Responsabilité : planification et suivi des actes infirmiers, exécution des prescriptions, traçabilité des soins. Ce module consomme les données du Dossier Patient et produit des comptes-rendus de soins. Il orchestre la coordination entre médecins et infirmiers sans stocker lui-même les données médicales.

#### Module Restauration

Responsabilité : prévision des repas, gestion des stocks alimentaires, adaptation des menus selon les régimes et allergies. Ce module reçoit du module Admission le nombre de patients et leur identifiant, puis consulte le module Dossier Patient pour récupérer les contraintes alimentaires. Il ne stocke pas les allergies — il les lit à la source.

#### Module Logistique

Responsabilité : état des chambres (libre / occupée / à nettoyer), planification des équipes d'entretien, gestion des stocks de produits, tickets de maintenance. Ce module reçoit les événements d'admission et de sortie du module Admission pour mettre à jour l'état des chambres en temps réel — c'est précisément ce qui aurait évité l'incident de la chambre 112.

#### Module RH

Responsabilité : gestion du personnel — plannings, absences, contrats, dossiers individuels, conformité RGPD. Ce module est intentionnellement isolé : ses données sont strictement personnelles et ne doivent pas être accessibles depuis d'autres modules sans autorisation explicite.

#### Module Parc Automobile

Responsabilité : réservations de véhicules, suivi de l'entretien, gestion des coûts. Module autonome avec peu de dépendances vers les autres domaines.

#### Module Support IT

Responsabilité : système de ticketing, gestion des incidents techniques, suivi des interventions. Ce module, absent dans le SI actuel, est essentiel pour sortir du mode de support par email et téléphone.

#### Modules transversaux (cross-cutting)

Ces modules ne correspondent à aucun domaine métier mais traversent tout le système. Ils sont consommés par tous les autres modules via des interfaces stables et ne créent pas de dépendances inverses.

#### Identité et Accès

Authentification des utilisateurs, gestion des rôles (RBAC), contrôle des permissions par module. Chaque appel inter-module passe par ce contexte pour vérifier que l'utilisateur a le droit d'accéder à la ressource demandée.

#### Notifications

Alertes internes entre modules, envoi de messages vers les utilisateurs (interface, email, éventuellement SMS). Par exemple, quand le module Restauration détecte une allergie non couverte par le menu du jour, il délègue l'alerte à ce module sans implémenter lui-même la logique d'envoi.

#### Audit & Conformité

Journalisation de toutes les opérations sensibles sur les données de santé et RH : qui a accédé à quoi, quand, depuis quel rôle, avec quel résultat. Ce module reçoit des événements d'audit émis par les autres modules et les persiste dans un schéma dédié en lecture seule. Il expose également les fonctions nécessaires à la conformité RGPD : export de l'ensemble des données d'un patient, suppression sur demande, génération du registre des traitements. La rétention minimale des journaux est fixée à 12 mois conformément aux exigences définies dans les NFR.

### 6.3. Règles de dépendances

Les dépendances entre modules métier sont unidirectionnelles et explicites. Aucun cycle n'est toléré.

```text
Admission → Dossier Patient (crée le séjour)
Admission → Logistique (affecte une chambre)
Admission → Restauration (annonce le patient)
Soins → Dossier Patient (lit et écrit les actes)
Restauration → Dossier Patient (lit les allergies)

Support IT → (aucune dépendance métier)
RH → (aucune dépendance métier)
Parc Auto → (aucune dépendance métier)
```

Le module Dossier Patient ne connaît pas l'existence du module Restauration. C'est Restauration qui dépend de Dossier Patient, et non l'inverse. Ce principe s'applique à l'ensemble du graphe : un module en aval ne peut jamais créer une dépendance vers un module en amont qui le consomme.

Les modules transversaux suivent une logique inverse : ce sont les modules métier qui dépendent d'eux, et non l'inverse. Ils ne connaissent aucun module métier — ils reçoivent des événements sans savoir qui les émet.

```text
Identité & Accès ← tous les modules (authentification et contrôle RBAC)
Audit & Conformité ← tous les modules (journalisation des opérations sensibles)
Notifications ← tous les modules (délégation des alertes et événements)
```

### 6.4. Organisation des données

Chaque module possède son propre schéma dans la base de données partagée. Aucun module n'accède directement aux tables d'un autre module.

```text
DB: montvert
├── schema: admission
│ └── sejours, chambres, files_attente
├── schema: dossier_patient
│ └── patients, allergies, prescriptions, historique
├── schema: soins
│ └── actes, plannings_soins, traceabilite
├── schema: restauration
│ └── menus, stocks, previsions_repas
├── schema: logistique
│ └── chambres_etat, stocks_entretien, tickets
├── schema: rh
│ └── personnels, plannings, contrats
├── schema: parc_auto
│ └── vehicules, reservations, entretien
├── schema: support_it
│ └── tickets, incidents
│
├── schema: identite_acces         -- transversal
│ └── utilisateurs, roles, permissions, sessions
├── schema: audit             -- transversal, immuable
│ └── access_logs, change_logs, rgpd_requests, compliance_events
└── schema: notifications       -- transversal
    └── alertes, templates, historique_envois
```

Les schémas transversaux obéissent à des règles d'accès particulières. Le schéma `audit` est en écriture depuis tous les modules mais en lecture uniquement depuis l'interface d'administration et le DPO — aucun module métier ne peut modifier ou supprimer une entrée de journal. Cette contrainte d'immutabilité est garantie au niveau des permissions PostgreSQL sur le schéma.

Quand le module Restauration a besoin de savoir si un patient est allergique aux arachides, il appelle `DossierPatientModule.getAllergies(patientId)` — il ne fait pas une jointure SQL sur le schéma `dossier_patient`. De même, quand il doit alerter la cuisine d'une contrainte alimentaire non couverte, il délègue à `NotificationsModule.send()` sans implémenter lui-même la logique d'envoi.

## 7. Modélisation avec le C4

### 7.1. Niveau 1 – Diagramme de Contexte

Le diagramme de contexte offre une vue d'ensemble du SI de la Clinique du Mont Vert sans entrer dans les détails techniques. Il répond à une seule question : qui interagit avec le système et avec quels systèmes externes communique-t-il ?

Au centre figure le SI Clinique du Mont Vert — un monolithe modulaire centralisant l'ensemble des fonctions métier de l'établissement. Quatre groupes d'utilisateurs internes interagissent avec le système : le personnel médical, le personnel administratif, le personnel support (cuisine, entretien, parc auto) et l'équipe IT. En périphérie, quatre systèmes externes délimitent le contour du SI : l'Identity Provider pour l'authentification, la Carte Vitale pour la vérification des droits patients à l'admission, la Messagerie externe pour l'envoi d'alertes et de notifications, et les Autorités réglementaires (CNIL, ARS) pour les obligations de conformité.

Ce diagramme s'adresse à toutes les parties prenantes, techniques ou non.

![](images/doc.pdf-0016-00.png)

### 7.2. Niveau 2 – Diagramme de Conteneurs

Le diagramme de conteneurs zoome à l'intérieur du SI et répond à la question : de quelles grandes unités techniques le système est-il composé, et comment communiquent-elles ?

Le SI se décompose en trois conteneurs. L'Application Web, construite sur ASP.NET Core en C#, constitue l'unique point d'entrée pour tous les utilisateurs — ils y accèdent via un navigateur en HTTPS. Elle communique avec le Backend modulaire via des appels REST synchrones pour les opérations nécessitant une réponse immédiate, et via des événements internes in-process pour les notifications inter-modules. Le Backend modulaire, développé en C#/.NET 8, contient l'ensemble des modules métier et transversaux dans un seul processus déployable. C'est le cœur du système — il orchestre toute la logique métier et interagit avec les quatre systèmes externes : l'Identity Provider pour l'authentification, la Carte Vitale pour la vérification des droits patients, la Messagerie externe pour l'envoi d'alertes, et les Autorités réglementaires pour les obligations de conformité. Enfin, la Base de données PostgreSQL stocke les données de chaque module dans des schémas séparés, accessibles uniquement via les interfaces publiques des modules concernés.

Ce diagramme s'adresse aux architectes, développeurs et équipes DevOps.

![](images/doc.pdf-0017-00.png)

### 7.3. Niveau 3 – Diagramme de Composants

Le diagramme de composants zoome à l'intérieur d'un conteneur et répond à la question : quels composants structurent le code et comment s'organisent les responsabilités ?

Pour illustrer ce niveau, nous prenons le module Admission comme exemple représentatif. Il se compose de quatre composants internes.

L' **AdmissionController** est le point d'entrée HTTP du module. Il reçoit les requêtes de l'Application Web — par exemple HTTPS POST /admissions/nouveau-patient pour enregistrer un nouveau patient — valide les données entrantes et délègue le traitement au service.

L' **AdmissionService** constitue la façade publique du module au sens du DDD. C'est l'unique point d'entrée autorisé depuis l'extérieur du module. Il contient toute la logique métier : vérifier la disponibilité d'une chambre, créer le séjour, orchestrer l'ensemble du processus d'admission. Il appelle simultanément le Repository pour persister les données et l'EventPublisher pour notifier les autres modules.

L' **AdmissionRepository** , basé sur Entity Framework Core, est le seul composant autorisé à lire et écrire dans le schéma admission de PostgreSQL. Il exécute les opérations SQL — par exemple INSERT INTO admission.sejours — sans exposer la structure de la base aux autres composants.

L' **EventPublisher** publie l'événement PatientAdmis(patientId, chambreId) via le bus d'événements interne. Les modules Dossier Patient, Logistique et Restauration reçoivent cet événement de façon indépendante, sans que le module Admission ne connaisse leur existence — principe de découplage défini dans l'ADR-004.

Ce diagramme s'adresse aux architectes, développeurs et équipes DevOps.

![](images/doc.pdf-0018-02.png)

## 8. Décisions architecturales

Les décisions architecturales structurantes sont documentées sous forme d'ADR (Architecture Decision Records). Chaque ADR formalise une décision prise en réponse à une contrainte ou un besoin identifié, en précisant le contexte, les options considérées, la décision retenue et ses conséquences.

Trois décisions ont été formalisées pour la phase 1 du SI de la Clinique du Mont Vert :

- ADR-002 fixe le choix du langage principal — C#,
- ADR-003 documente le choix de PostgreSQL comme base de données principale
- ADR-004 définit le style de communication inter-modules retenu par une approche hybride.

Ces trois décisions sont interdépendantes et forment ensemble la colonne vertébrale technique de l'architecture retenue.

### ADR-002 - Choisir de la langue principal

Statut : Proposé Date: 2026-04-10 Auteurs: Irina Spiglazova Relecteurs: Équipe Architecture, Équipe DevOps, Équipe Backend, Équipe Produit

#### Contexte et problème

Le système d'information de la Clinique est en cours de refonte sous forme de monolithe modulaire. Dans ce contexte, le choix du langage conditionne directement la capacité à maintenir des frontières claires entre modules et à garantir la robustesse du système sur le long terme. Nous rencontrons plusieurs problèmes :

1. **Risque de couplage entre modules** : le système manipule des données de sensibilité différente. Il peut être difficile d'empêcher des accès non contrôlés entre modules.
2. **Encapsulation et contrôle des dépendances** : la qualité de l'isolation des modules varie fortement selon les technologies disponibles.
3. **Risque de perte de qualité et d'accumulation de dette technique sur le long terme :** le système est destiné à une exploitation sur 10+ ans.
4. **Capacité limitée de l’équipe IT** : une technologie trop complexe ou exigeante peut ralentir le développement et rendre la maintenance difficile pour une équipe restreinte.
5. **Contraintes d’intégration avec l’existant** : un écart important avec l’écosystème actuel (Active Directory, SQL Server, C#) peut compliquer l’interopérabilité.
6. **Risque de dépassement des coûts** : l’adoption d’un nouveau langage peut entraîner des coûts supplémentaires (formation, productivité initiale, recrutement).

#### Décision drivers

- Garantir une forte isolation des modules
- Assurer un bon niveau d’encapsulation et de contrôle des dépendances
- Garantir la pérennité et la qualité du système sur le long terme
- Maintenir une complexité adaptée à la taille de l’équipe
- Faciliter l’intégration avec l’écosystème existant
- Respecter les contraintes budgétaires

#### Options considérées

#### Option 1 : TypeScript

Avantages :
- Productivité élevée et rapidité de développement
- Syntaxe simple et largement adoptée
- Large disponibilité de développeurs sur le marché

Inconvénients :
- Encapsulation limitée (contrôle faible au runtime)
- Système de types moins strict que les langages fortement typés
- Risque de dérive architecturale sans discipline stricte

#### Option 2 : Java

Avantages :
- Typage statique fort et contrôle strict à la compilation
- Encapsulation robuste et respect des frontières de modules
- Écosystème mature pour les systèmes critiques

Inconvénients :
- Verbosité du langage, courbe d'apprentissage plus élevée
- Productivité plus faible
- Rupture avec les compétences actuelles de l'équipe

-

#### Option 3 : C#

Avantages :
- Typage statique fort et bonne encapsulation
- Bon équilibre entre robustesse et productivité
- Intégration naturelle avec l’écosystème existant
- Bonne lisibilité et structuration du code
- Écosystème stable et bien outillé

Inconvénients :
- Risque de dépendance à l'écosystème Microsoft
- Profils C# potentiellement moins disponibles sur le marché

#### Décision

Nous adoptons **C#** comme langage principal pour le développement du système d'information de la Clinique du Mont Vert. Ce choix repose sur les principes suivants :
- Chaque module métier est défini comme un projet C# indépendant ( .csproj )
- Les composants internes d'un module sont systématiquement déclarés internal , rendant toute violation de frontière détectable à la compilation
- Seules les façades publiques de chaque module sont exposées via des interfaces public

#### Conséquences

#### Positives
- Encapsulation des modules vérifiée automatiquement à la compilation, sans dépendre de la discipline des développeurs
- Réduction du risque de couplage non contrôlé entre modules manipulant des données de sensibilité différente
- Compatibilité native avec l'infrastructure existante (Active Directory, SQL Server) sans couche d'intégration supplémentaire
- Migration progressive de Planif-INF vers la nouvelle architecture possible sans réécriture immédiate

#### Négatives
- Dépendance à l'écosystème Microsoft sur le long terme
- Profils C# moins disponibles sur le marché
- Absence d'équivalent natif à Spring Modulith : l'outillage pour le monolithe modulaire strict devra être construit ou assemblé manuellement

#### Actions requises
- Définir la structure des projets .csproj par module métier
- Établir les conventions d'encapsulation (internal / public) et les documenter
- Mettre en place des tests architecturaux pour vérifier les frontières inter-modules
- Planifier la migration progressive de Planif-INF vers la nouvelle architecture
- Définir la stratégie d'authentification via Active Directory

**Liens**

ADR-003 — Choix de la base de données principale ADR-004 – Choisir du style de communication principal (API, REST vs Events)

### ADR-003 — Choix de la base de données principale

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

### ADR-004 — Choix du style de communication inter-modules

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

## 9. Analyse critique et trade-offs

### 9.1. Monolithe modulaire vs microservices

Le choix du monolithe modulaire constitue le trade-off central de cette architecture.

**Gains.** Un seul processus à déployer, monitorer et maintenir — c'est une simplification opérationnelle majeure pour une équipe IT restreinte. Les transactions ACID s'appliquent nativement à l'ensemble du système sans coordination distribuée. Le coût d'infrastructure est contenu, ce qui respecte les contraintes budgétaires de la phase 1.

**Limites.** Scalabilité verticale uniquement — impossible de faire évoluer un module indépendamment des autres. Un bug critique peut mettre en danger l'ensemble du système. Le déploiement d'une correction mineure implique de redéployer la totalité de l'application.

**Points de vigilance.** Sans discipline stricte sur les frontières (tests architecturaux, conventions d'encapsulation définis dans l'ADR-002), le monolithe modulaire peut dériver vers un monolithe classique non structuré — le fameux "big ball of mud". La contrainte d'immutabilité du schéma audit doit être enforced au niveau PostgreSQL, pas seulement par convention.

### 9.2. Sécurité renforcée vs expérience utilisateur

L'exigence de MFA et de contrôle d'accès RBAC par module améliore la sécurité des données de santé mais introduit une friction pour les utilisateurs.

**Gains.** Conformité RGPD assurée, traçabilité complète des accès, réduction du risque de fuite de données médicales — exigences critiques signalées par l'ARS.

**Limites.** Un personnel avec un faible niveau de maîtrise numérique peut trouver l'authentification forte contraignante, notamment la nuit lors des gardes. Un agent d'entretien qui doit saisir un code MFA pour marquer une chambre "à nettoyer" — c'est une barrière inutile par rapport à la sensibilité des données concernées.

**Points de vigilance.** Différencier les niveaux d'exigence selon la sensibilité des données. Le MFA est justifié pour l'accès aux données médicales et RH. Pour les modules Logistique et Parc Auto, une authentification simple suffit. Si ce n'est pas différencié, le risque est que les utilisateurs contournent les mesures de sécurité.

### 9.3. Communication hybride : cohérence forte vs couplage faible

L'ADR-004 retient une approche hybride — synchrone pour les lectures, événements pour les notifications.

**Gains.** Faible couplage sur les flux de notification : le module Admission ignore l'existence de Logistique et Restauration. L'événement PatientAdmis permet d'ajouter un nouveau consommateur sans modifier le code de l'émetteur — extensibilité préservée.

**Limites.** Deux styles de communication à maîtriser simultanément. La cohérence des données n'est plus immédiate sur les flux événementiels — si Logistique consomme PatientAdmis

avec un délai, la chambre reste marquée "libre" pendant quelques secondes. Le SLO fixe ce délai à 15 minutes maximum, mais la valeur réelle dépend de l'implémentation du bus d'événements.

**Points de vigilance.** Le bus d'événements est in-process (sans broker externe comme Kafka ou RabbitMQ). C'est un choix pragmatique pour la phase 1, mais il signifie que si le processus plante entre l'émission d'un événement et sa consommation, l'événement est perdu. Une stratégie de persistance des événements non consommés doit être prévue.

### 9.4. PostgreSQL vs SQL Server : coût vs continuité

**Gains.** Zéro coût de licence, isolation native par schéma, row-level security pour la conformité RGPD — cohérent avec les contraintes budgétaires.

**Limites.** Coexistence temporaire avec SQL Server existant (MV-SQL01) pendant la migration. L'équipe IT actuelle maîtrise probablement mieux SQL Server que PostgreSQL — coût de formation à anticiper.

**Points de vigilance.** La migration progressive des bases Access locales (Planif-INF, Stock-Cuisine, ParcAuto) vers PostgreSQL est un risque opérationnel non négligeable. Une interruption de service pendant la migration peut impacter directement les soins.

### 9.5. Simplicité initiale vs évolutivité long terme

L'architecture est conçue pour être stable sur 10+ ans avec une équipe IT modeste. Ce choix est cohérent mais crée une tension.

**Gains.** Lisibilité du code, documentation des décisions via les ADR, frontières claires entre modules — tout cela facilite l'onboarding de nouveaux développeurs.

**Limites.** Si la clinique croît — 500 lits, 3 sites, intégration avec des systèmes nationaux — le monolithe modulaire atteindra ses limites. La migration vers des microservices sera coûteuse même avec des frontières bien définies.

**Points de vigilance.** Les bounded contexts définis aujourd'hui doivent être documentés précisément. C'est le seul investissement qui rendra une migration future moins douloureuse.

## 10. Analyse par parties : technique, normes, audit, budget

#### Front-end — Application Web

**Rôle.** Point d'entrée unique pour tous les utilisateurs. Interface navigateur en ASP.NET Core, C#.

**Avantages.** Un seul front-end à maintenir, stack unifié C# sans JavaScript séparé, déploiement simplifié.

**Inconvénients.** Interface unique pour des profils très hétérogènes — médecins, agents de cuisine, équipe IT. Le risque est de créer une interface trop complexe pour les utilisateurs peu à l'aise avec le numérique.

**Risques.** Risque élevé sur l'ergonomie. Si l'interface est mal conçue, le personnel contourne le SI et revient aux emails et cahiers papier — reproduisant exactement le problème actuel.

**Coût.** Inclus dans le développement principal. Pas de licence front-end séparée.

**Conformité.** Doit respecter les recommandations RGPD sur l'affichage des données sensibles — masquage partiel des données médicales selon le rôle.

**Auditabilité.** Faible directement, mais chaque action déclenchée depuis l'interface génère un événement tracé par le module Audit & Conformité.

#### Back-end — Backend modulaire

**Rôle.** Cœur du système. Contient l'ensemble des modules métier et transversaux dans un seul processus C#/.NET 8.

**Avantages.** Transactions ACID natives, pas de latence réseau inter-modules, déploiement simple, testabilité élevée si les frontières sont respectées.

**Inconvénients.** Un seul point de défaillance — si le processus tombe, tout le SI est indisponible. Scalabilité uniquement verticale.

**Risques.** Risque élevé de dérive architecturale si les tests de frontières (ArchUnit ou équivalent C#) ne sont pas mis en place dès le début. Sans eux, le monolithe modulaire peut devenir un monolithe non structuré en quelques mois.

**Coût.** Coût de développement principal. Pas de licence .NET — open source depuis .NET Core.

**Conformité.** L'encapsulation par projet .csproj (ADR-002) garantit que les violations de frontières sont détectées à la compilation. Bonne pratique en cohérence avec les exigences de maintenabilité.

**Auditabilité.** Bonne — chaque module émet des événements d'audit consommés par le module Audit & Conformité.

#### Données — PostgreSQL

**Rôle.** Stockage centralisé avec isolation par schéma. Chaque module possède son propre schéma, inaccessible directement depuis les autres modules.

**Avantages.** Isolation native des données, row-level security, zéro coût de licence, bonne intégration avec C# via Entity Framework Core.

**Inconvénients.** Coexistence temporaire avec SQL Server existant (MV-SQL01) pendant la migration. Compétences PostgreSQL moins répandues dans les équipes Microsoft.

**Risques.** Risque moyen. La migration progressive des bases Access locales (Planif-INF, Stock-Cuisine, ParcAuto) est un risque opérationnel — une erreur de migration peut impacter directement les soins.

**Coût.** Zéro licence. Coût humain de migration et de formation à prévoir.

**Conformité.** Excellente — le schéma audit immuable (écriture autorisée, suppression interdite) répond directement aux exigences RGPD de traçabilité sur 12 mois minimum. Le row-level security permet un contrôle d'accès fin aux données de santé (article 9 RGPD).

**Auditabilité.** Très bonne. Le schéma audit est en lecture seule pour l'administration et le DPO — aucun module métier ne peut effacer des traces.

#### Sécurité — Identité & Accès

**Rôle.** Authentification des utilisateurs via l'Identity Provider externe (Active Directory · MFA), gestion des rôles RBAC par module.

**Avantages.** Contrôle d'accès centralisé, intégration avec l'infrastructure existante (AD), MFA conforme aux recommandations ARS.

**Inconvénients.** Active Directory en Windows Server 2012 R2 est en fin de vie — l'intégration est possible mais fragile sur le long terme.

**Risques.** Risque élevé si le niveau d'exigence MFA n'est pas différencié selon la sensibilité des données. Un agent d'entretien confronté à une double authentification pour marquer une chambre contournera le système.

**Coût.** Coût de mise à niveau de l'Active Directory à prévoir en phase 2. En phase 1, intégration avec l'existant.

**Conformité.** MFA obligatoire pour l'accès aux données de santé — exigence explicite des drivers réglementaires (ARS). RBAC conforme aux principes de minimisation des accès du RGPD.

**Auditabilité.** Bonne — chaque accès aux données de santé est journalisé en temps réel. 100% des accès tracés selon le SLO défini.

#### Intégration — Systèmes externes

**Rôle.** Quatre systèmes externes : Identity Provider, Carte Vitale, Messagerie externe (SMTP · SMS), Autorités réglementaires (CNIL, ARS).

**Avantages.** Périmètre d'intégration limité et bien défini. Les dépendances externes sont isolées dans des adaptateurs au niveau du Backend.

**Inconvénients.** La Carte Vitale impose un format d'échange standardisé (SESAM-Vitale) dont la complexité d'intégration est sous-estimée dans le dossier actuel.

**Risques.** Risque moyen sur la Carte Vitale — l'intégration SESAM-Vitale nécessite une certification spécifique et des tests d'homologation. Risque faible sur SMTP — Exchange 2013 existant peut être réutilisé en phase 1.

**Coût.** Coût de certification SESAM-Vitale à anticiper. Potentiellement significatif sur le budget phase 1.

**Conformité.** La notification CNIL en moins de 72h en cas d'incident est une obligation légale — elle doit être automatisée via le module Audit & Conformité, pas manuelle.

**Auditabilité.** Chaque appel à un système externe doit être tracé — succès, échec, délai de réponse.

#### Infrastructure & Exploitation

**Rôle.** Hébergement du SI, disponibilité 24/7, sauvegardes, monitoring.

**Avantages.** Architecture simple à opérer — un seul processus, une seule base de données. Pas d'orchestration de conteneurs ni de réseau distribué à gérer.

**Inconvénients.** Infrastructure vieillissante à intégrer progressivement. Pas de redondance décrite dans le dossier actuel.

**Risques.** Risque élevé sur la disponibilité 24/7. Le SLO de 99,9% (43 minutes de downtime mensuel maximum) est difficile à atteindre sans redondance matérielle ou virtualisation. Une panne serveur unique met tout le SI hors service.

**Coût.** Infrastructure à préciser — hébergement on-premise ou cloud. Le budget de 200 000 € doit intégrer le coût d'une infrastructure redondante pour respecter les SLA.

**Conformité.** RPO ≤ 1h et RTO ≤ 4h imposent une stratégie de sauvegarde et de reprise documentée et testée.

**Auditabilité.** Un monitoring applicatif (uptime, temps de réponse p95) est nécessaire pour mesurer les SLI définis en section 4.

#### Gouvernance

**Rôle.** Documentation, processus de décision, responsabilités, évolution du système.

**Avantages.** Les ADR formalisent les décisions structurantes — toute l'équipe sait pourquoi C#, pourquoi PostgreSQL, pourquoi l'approche hybride. Facilite l'onboarding et réduit la dette de connaissance.

**Inconvénients.** La gouvernance repose sur la discipline de l'équipe IT interne, dont le niveau est décrit comme modeste dans les hypothèses du projet.

**Risques.** Risque moyen. Sans DPO désigné et sans processus de revue des ADR, les décisions architecturales dérivent silencieusement. Un module RH mal isolé peut exposer des données personnelles sans que personne ne le détecte.

**Coût.** Faible en phase 1 — les ADR sont rédigés en interne. Coût humain de maintien à prévoir sur le long terme.

**Conformité.** Le RGPD exige la tenue d'un registre des traitements — le module Audit & Conformité le génère automatiquement. Le DPO doit être formellement désigné.

**Auditabilité.** Très bonne si les ADR sont maintenus à jour et si les revues d'architecture sont planifiées (voir section 13 — Révision et audit).

## 11. Sécurité, conformité, cloud, IA, sobriété

#### Sécurité

**Authentification et autorisation.** L'accès au SI passe par l'Identity Provider (Active Directory). Le MFA est obligatoire pour les données de santé et RH. Le contrôle d'accès RBAC est géré par le module transversal Identité & Accès — chaque appel inter-module vérifie les droits, indépendamment de l'interface.

**Chiffrement et secrets.** Les communications sont chiffrées en TLS (HTTPS). Les données de santé et RH sont chiffrées au repos. Les secrets (connexions PostgreSQL, clés API) ne sont jamais stockés en clair — gestionnaire de secrets à mettre en place dès la phase 1.

**Traçabilité et vulnérabilités.** 100% des accès aux données de santé sont journalisés en temps réel par le module Audit & Conformité. Les dépendances NuGet font l'objet d'un scan régulier. L'infrastructure existante (Exchange 2013, Windows Server 2012 R2) représente une surface d'attaque prioritaire à traiter.

#### RGPD / Conformité

**Isolation et minimisation.** Les données de santé et RH sont isolées dans des schémas PostgreSQL distincts. Chaque module ne stocke que les données dont il a besoin — le module Restauration consulte les allergies à la source sans les dupliquer.

**Droits et traçabilité.** Le module Audit & Conformité génère automatiquement le registre des traitements et permet l'export ou la suppression complète des données d'un patient en moins de 72 heures. Le schéma audit est immuable au niveau PostgreSQL — aucune suppression de traces possible.

**Responsabilités.** Un DPO doit être formellement désigné. La notification CNIL en cas d'incident est automatisée — délai légal de 72 heures.

#### Cloud

Le SI est déployé **on-premise** en phase 1. Les données de santé imposent un contrôle strict de leur localisation — un hébergement cloud public nécessiterait une AIPD et un contrat de sous-traitance RGPD incompatibles avec l'échéance de janvier 2027.

L'architecture reste cloud-ready : un monolithe C#/.NET 8 se conteneurise facilement pour une migration en phase 2 sans refactoring majeur. Le risque principal est la disponibilité 24/7 — atteindre 99,9% en on-premise nécessite un serveur de secours et une stratégie de basculement explicite.

#### IA

Aucune brique IA en phase 1 — choix délibéré. Le budget de 200 000 € et l'échéance contrainte imposent de prioriser la stabilisation du SI de base. Des cas d'usage phase 2 sont identifiés (détection d'interactions médicamenteuses, prédiction d'occupation des lits) mais nécessiteront une AIPD, une conformité AI Act et une validation médicale préalable.

#### Sobriété

Le monolithe modulaire est sobre par construction — un seul processus, pas d'orchestration, pas de trafic inter-services. Pour 50–80 sessions en pic, un serveur de moyenne gamme suffit. Le volume de stockage PostgreSQL est estimé à quelques dizaines de Go sur 3 ans. Une architecture microservices aurait requis une infrastructure 3 à 5 fois plus coûteuse pour le même résultat fonctionnel.

## 12. Analyse des risques architecturaux

### R1 — Point unique de défaillance

Le monolithe modulaire est un processus unique. Une panne du serveur met l'intégralité du SI hors service — admissions, soins, restauration, logistique. La clinique fonctionne 24/7.

Probabilité : moyenne. Impact : critique. Criticité : élevée.

Mitigation : serveur de secours avec basculement automatique, stratégie de sauvegarde PostgreSQL conforme aux SLO (RPO ≤ 1h, RTO ≤ 4h), procédures dégradées documentées pour les soins critiques.

### R2 — Dérive architecturale du monolithe modulaire

Sans tests de frontières inter-modules (ArchUnit ou équivalent C#), les développeurs peuvent créer des dépendances directes entre modules — contournant les Facades. En quelques mois, le monolithe modulaire peut devenir un monolithe non structuré impossible à maintenir.

Probabilité : élevée (équipe IT modeste, pas de culture architecture établie). Impact : fort sur la maintenabilité long terme. Criticité : élevée.

Mitigation : tests architecturaux obligatoires dès le début du projet, conventions d'encapsulation documentées dans l'ADR-002, revues de code systématiques sur les dépendances inter-modules.

### R3 — Infrastructure existante en fin de vie

Exchange 2013 et Windows Server 2012 R2 (Active Directory) ne reçoivent plus de mises à jour de sécurité. Ils constituent une surface d'attaque connue, signalée par l'ARS.

Probabilité : élevée (vulnérabilités non patchées connues). Impact : critique (compromission possible des données de santé). Criticité : très élevée.

Mitigation : isolation réseau immédiate de ces systèmes, planification de leur remplacement en phase 2, ne pas les exposer directement à Internet.

### R4 — Migration des bases existantes

La migration des bases Access locales (Planif-INF, Stock-Cuisine, ParcAuto) vers PostgreSQL est un risque opérationnel. Une erreur de migration peut entraîner une perte de données ou une interruption de service pendant la transition.

Probabilité : moyenne. Impact : moyen à fort selon le module. Criticité : moyenne.

Mitigation : migration progressive module par module, double saisie temporaire pendant la transition, tests de non-régression avant chaque bascule, sauvegarde complète avant chaque migration.

### R5 — Perte d'événement in-process

Le bus d'événements est in-process, sans broker externe. Si le processus s'arrête entre la publication d'un événement PatientAdmis et sa consommation par Logistique ou Restauration, l'événement est perdu — une chambre reste marquée occupée, un repas n'est pas préparé.

Probabilité : faible en fonctionnement normal, élevée en cas de crash. Impact : fort sur la cohérence des données. Criticité : moyenne.

Mitigation : persistance des événements non consommés dans la base avant publication (pattern outbox), mécanisme de rejeu au redémarrage du processus.

### R6 — Dépassement budgétaire

Le budget de 200 000 € couvre le développement mais sous-estime potentiellement : la certification SESAM-Vitale (Carte Vitale), la mise à niveau matérielle pour la redondance, et la formation PostgreSQL de l'équipe.

Probabilité : élevée. Impact : fort (risque de livraison partielle). Criticité : élevée.

Mitigation : priorisation explicite des modules phase 1, provision budgétaire pour la certification Carte Vitale, évaluation des coûts infrastructure avant démarrage.

![](images/doc.pdf-0034-00.png)

Les risques R2 et R3 sont les plus critiques — l'un menace la qualité long terme du système, l'autre la sécurité immédiate des données de santé.

## 13. Révision et audit de lʼarchitecture

#### Étape 1 — Présentation des business drivers et exigences critiques

Les drivers prioritaires du SI de la Clinique du Mont Vert sont la disponibilité 24/7, la conformité RGPD sur les données de santé, et le respect du budget de 200 000 € en phase 1. Ces trois contraintes conditionnent directement les choix architecturaux et définissent les attributs de qualité à évaluer en priorité.

#### Étape 2 — Présentation de l'architecture retenue

Monolithe modulaire C#/.NET 8, déployé on-premise, avec trois conteneurs : Application Web (ASP.NET Core), Backend modulaire (modules métier + transversaux), PostgreSQL (schémas séparés par module). Communication hybride : REST synchrone pour les lectures, événements in-process pour les notifications. Voir sections 5 à 7 pour le détail.

#### Étape 3 — Utility Tree

![](images/doc.pdf-0035-00.png)

#### Étape 4 — Priorisation des scénarios

Par ordre de criticité décroissante :

1. Disponibilité continue 24/7 — impact direct sur les soins
2. Contrôle d'accès et traçabilité RGPD — obligation légale non négociable
3. Notification CNIL en cas d'incident — délai légal de 72h
4. Performance sous charge — SLO p95 < 2s
5. Cohérence des événements inter-modules — cohérence des données métier
6. Maintenabilité des frontières modulaires — qualité long terme
