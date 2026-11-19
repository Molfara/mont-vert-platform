# Dossier technique et opérationnel de la clinique Mont Vert

***

_Travail réalisé par Irina Spiglazova_

## Table des matières

- **I. Note de cadrage**
  - 1\. Contexte de la Clinique du Mont Vert
    - 1.1\. Organisation commanditaire
    - 1.2\. Situation initiale (AS-IS)
    - 1.3\. Déclencheurs du projet
    - 1.4\. Enjeux stratégiques
    - 1.5\. Parties prenantes (cartographie initiale)
  - 2\. Objectifs à atteindre — SMART
  - 3\. Méthode de conduite choisie et justifiée
  - 4\. Budget alloué
  - 5\. Ressources internes et externes
  - 6\. Contraintes identifiées
  - 7\. Risques et solutions de contournement
  - 8\. Délais de réalisation
  - 9\. Exigences (qualité, normes)
  - 10\. Plan de communication
- **II. Cahier de charge fonctionnel**
  - 1\. Préambule — Contexte fonctionnel
  - 2\. Recueil des besoins — outils et techniques
    - 2.1\. Cartographie des parties prenantes
    - 2.2\. Techniques de recueil (3 complémentaires + analyse documentaire)
    - 2.3\. Traçabilité
  - 3\. Analyse de la problématique (SWOT + PESTEL)
    - 3.1\. SWOT 5×5
    - 3.2\. Lecture croisée
    - 3.3\. PESTEL (secteur santé lourdement régulé)
    - 3.4\. Axes stratégiques
    - 3.5\. Alignement stratégie ↔ objectifs projet
  - 4\. Objectifs SMART & périmètre
    - 4.1\. Objectifs SMART
    - 4.2\. Périmètre
  - 5\. Définition du besoin — arbre fonctionnel, user stories, règles métier
    - 5.1\. Arbre fonctionnel
    - 5.2\. User stories clés (avec critères d'acceptation)
    - 5.3\. Règles métier
  - 6\. Principes directeurs & choix de solution
    - 6.2\. Comparaison du type de solution (critères pondérés)
  - 7\. Matrice priorité × faisabilité (MoSCoW)
  - 8\. KPI projet & produit
  - 8\.1 KPI produit (preuve de l'atteinte des objectifs)
  - 8\.2 KPI projet (COPIL, à seuils d'action)
  - 9\. Étapes d'implémentation priorisées (paliers de valeur)
  - 10\. Exigences non-fonctionnelles (chiffrées et testables)
  - 11\. Données et flux — niveau métier
- **III. Cahier de charge technique**
  - 1\. Préambule — rappel du cadre
  - 2\. Validation des besoins fonctionnels en techniques (matrice de traçabilité)
  - 3\. Spécifications fonctionnelles techniques détaillées
  - 4\. Modélisation des processus métiers — UML
    - 4.1\. Diagramme de cas d'utilisation
    - 4.2\. Diagramme de séquence
    - 4.3\. Diagramme de classes
    - 4.4\. Diagramme d'activité
  - 5\. Architecture applicative & recommandation d'infrastructure (+ outils IA)
    - 5.1\. Pattern retenu et alternatives évaluées
    - 5.2\. Composants
    - 5.3\. Intégration d'outils IA
  - 6\. Contenu et schémas des bases de données
    - 6.1\. Modèle conceptuel des données (MCD)
    - 6.2\. Modèle logique des données (MLD)
    - 6.3\. Modèle physique des données (MPD) & dictionnaire de données
    - 6.4\. Dictionnaire de données — champs sensibles ou notables
  - 7\. Gestion et exploitation des données massives
  - 8\. Sécurité — RGPD (art. 9) + accessibilité PSH
  - 9\. Rapport d'évaluation des risques techniques
  - 10\. Plan de développement logiciel et priorisation MoSCoW
  - 11\. Plan de maintenance (tests de conformité + dates d'audit)
  - 12\. Documentation

## I. Note de cadrage

### 1. Contexte de la Clinique du Mont Vert

#### 1.1. Organisation commanditaire

|Élément|Clinique du Mont Vert|
|---|---|
|Nom et statut juridique|Clinique du Mont Vert — établissement privé de santé|
|Secteur d'activité|Santé — médecine et chirurgie (orthopédie, cardiologie)|
|Taille|250 salariés (médecins, infirmiers, administratifs, logistique, IT) ; 180 lits ; ~350 patients/semaine dont 20 % en ambulatoire|
|Localisation / périmètre géographique|Route des Aubiers, 9780 Frégouville-les-Bains — site unique en périphérie d'une grande agglomération régionale|
|Direction sponsor|Direction Générale (pilotage stratégique, arbitrage budgétaire)|
|Service porteur du besoin|Service Informatique (responsable de l'infrastructure SI et de la transition numérique)|

#### 1.2. Situation initiale (AS-IS)

**Plan métier** — La clinique fonctionne au travers de 9 services largement autonomes (Accueil, Médical, Soins infirmiers, Cuisine, RH, Entretien, IT, Parc auto, Direction), chacun avec ses propres outils (Excel, e-mails, cahiers papier). Conséquences observées : ressaisie des données patients à chaque étape, transmission peu fiable des allergies entre l'accueil et la cuisine, temps d'attente moyen de 1h15 à l'accueil aux heures de pointe, écarts fréquents entre repas prévus et réels (60 annoncés / 48 servis), et incidents de coordination (ex. chambre 112 déclarée libre alors qu'occupée).

**Plan technique** — Infrastructure vieillissante : 2 contrôleurs de domaine (Windows Server 2012 R2 / 2016), messagerie Exchange 2013 on-prem (TLS 1.0, sans MFA), pare-feu UTM de 2017 au firmware en retard, ~220 postes dont 30 Windows 10 21H2 (fin de support < 12 mois). Réseau segmenté en 5 VLAN mais ACL permissives et absence de micro-segmentation métier (équipements biomédicaux parfois accessibles depuis le réseau bureautique). Sauvegardes Veeam nightly

sans règle 3-2-1 ni site de secours (RTO estimé 24-72h). Plusieurs applications "maison" (Access, SQL Express) tournent localement sur des postes de service — dette technique de type shadow IT. Aucun outil de ticketing IT, aucune GED.

**Plan organisationnel** — Gouvernance par service, sans pilotage SI transversal jusqu'ici. Compétences numériques très hétérogènes selon les profils (du médecin au personnel d'entretien). La clinique dispose en revanche d'une expérience de gestion de projet qualité (certification ISO déjà obtenue), un atout pour la conduite du changement.

#### 1.3. Déclencheurs du projet

Quatre déclencheurs concomitants justifient le lancement du projet en 2026 :

1. **Fin de vie technique** — les hyperviseurs (2015/2016), Windows Server 2012 R2 et Exchange 2013 sont hors support actif, créant une dette technique critique sans chemin de mise à jour maîtrisé ;

2. **Réglementaire** — un rapport de l'ARS a formellement alerté la clinique sur l'insuffisance de ses pratiques en cybersécurité ; dans les trois mois précédant le lancement, plusieurs incidents ont été enregistrés dont une perte de clé USB contenant des dossiers patients et une prescription envoyée à la mauvaise infirmière ; par ailleurs, la gestion des données de santé des patients et des données personnelles du personnel n'est pas conforme au RGPD (dispersion sur papier et disques locaux, droits d'accès trop larges, absence de DLP et de traçabilité) ;

3. **Opportunité technologique** — la direction exprime une ambition explicite de positionner la clinique comme établissement innovant, notamment via l'intégration de l'IA prédictive (anticipation de l'occupation des lits, prévision des repas) et la dématérialisation des processus métier.

4. **Décision stratégique** — la Direction Générale a voté en novembre 2024 un budget de 200 000 € TTC et fixé une échéance de mise en service au 1er janvier 2027, dans un contexte de pression concurrentielle accrue (ouverture d'une nouvelle clinique à 30 km) ;

**Critères transversaux 2026** : les données traitées sont des données de santé à caractère personnel (RGPD, obligation d'hébergeur HDS) ; le projet inclut une composante IA (optimisation des soins — à qualifier au regard de l'IA Act, risque potentiellement élevé) ; l'arrêt de l'infrastructure on-premise contribue à la sobriété numérique (Green IT).

#### 1.4. Enjeux stratégiques

|Niveau|Question|Clinique du Mont Vert|
|---|---|---|
|Stratégie de l'organisation|À quelle orientation stratégique ce projet contribue ?|Orientation définie par la Direction : "Passer d'une gestion fragmentée et réactive à une gestion centralisée, prédictive et sécurisée, s'appuyant sur des solutions numériques et intelligentes" — plan de transformation à 3 ans, phase 1 au 1er janvier 2027|
|Objectifs business / mission|Quels indicateurs business sont visés ?|Centralisation et fiabilisation des données (patients, RH, logistique) dans un système unique et sécurisé ; automatisation des processus inter-services pour réduire les délais et les erreurs ; conformité RGPD sur l'ensemble des données sensibles traitées|
|Différenciation / positionnement|Qu'est-ce que cela change par rapport à la concurrence ou à la situation antérieure ?|Dans un contexte de concurrence accrue, la modernisation du SI permettra à la clinique de se démarquer en offrant un parcours patient plus fluide et fiable, tout en affirmant son positionnement d'établissement innovant grâce à l'adoption de technologies telles que l'IA prédictive, l'hébergement cloud sécurisé et la dématérialisation des processus métier.|
|Impact sociétal / RSE|Y a-t-il un enjeu de service public, d'inclusion, d'environnement ?|Sécurité des soins (données patients fiables et traçables) ; conformité RGPD sur des données de santé classées sensibles ; accessibilité numérique pour un personnel aux compétences hétérogènes|

#### 1.5. Parties prenantes (cartographie initiale)

|**Catégorie**|**Clinique du Mont Vert**|
|---|---|
|Sponsor (décideur, finance)|Direction Générale (budget 200 000 € pour la phase 1, mise en service visée au 1er janvier 2027)|
|MOA (maîtrise d'ouvrage métier)|Responsables de services : Accueil, Médecins, Infirmiers, RH, Cuisine, Entretien, Parc Auto|
|MOE (maîtrise d’œvre) interne|Service Informatique (responsable infrastructure, sécurité, déploiement)|
|MOE externe|Prestataire(s) de développement et intégration à sélectionner|
|Utilisateurs finaux|250 salariés : médecins, infirmiers, personnel administratif, agents logistiques|
|Régulateurs / contrôleurs|ARS (cybersécurité et conformité données de santé), CNIL (RGPD)|
|Partenaires|Fournisseurs cloud et IA, prestataires de maintenance|

### 2. Objectifs à atteindre — SMART

|**#**|**Objectif**|**Métrique / cible**|**Échéance**|
|---|---|---|---|
|O1|Conformité & sécurité|0 non-conformité majeure ARS résiduelle ; 0 vulnérabilité critique (CVSS ≥ 9.0), audit externe|01/01/2027|
|O2|Coordination & qualité de soin|Attente accueil < 30 min (vs 1h15) ; 0 incident de transmission d'information par mois|30/06/2027|
|O3|Continuité & souveraineté|RTO < 4h (vs 24-72h) via HDS souverain, PRA testé|01/01/2027|
|O4|IA prédictive en cardiologie (conditionnel)|POC d'évaluation de la probabilité de pathologies cardiaques (ECG, examens, antécédents), aide à l'évaluation médicale uniquement — sous réserve de qualification IA Act (risque élevé, Annexe III) et validation clinique préalable|31/12/2027|
|O5|Unification du SI & dématérialisation|100 % des 9 services sur GED unifiée + annuaire consolidé ; dématérialisation > 90 % à M+3|01/01/2027|

### 3. Méthode de conduite choisie et justifiée

##### Méthode retenue : hybride.

- **Cascade** pour le cadrage et la recette/audits — justification : la date dure (01/01/2027) et la conformité ARS imposent des jalons fermes et opposables.

- **Agile (Scrum, sprints de 2 semaines)** pour le développement — justification : le périmètre fonctionnel (ergonomie, règles de coordination) doit être affiné en ateliers avec les services.

##### Alternatives écartées :

- _Full agile_ — écartée : date de livraison fixe incompatible avec un backlog ouvert.

- _Cascade pure_ — écartée : risque de tunnel, aucun feedback utilisateur avant la fin.

**Cadre de gouvernance :** sprints bimensuels, COPIL mensuel + COPIL ARS dédié à la conformité, Sprint Review avec les services.

### 4. Budget alloué — complet (3 niveaux)

Enveloppe de 200 000 € TTC, ventilée par phase et par nature, réserve incluse.

|**Poste**|**Conception**|**Réalisation**|**Déploiement**|**Total**|
|---|---|---|---|---|
|RH internes (DSI, comité projet)|15 000|60 000|10 000|85 000|
|Prestation externe (dev, audits)|5 000|35 000|5 000|45 000|
|Infra HDS + licences|—|20 000|8 000|28 000|
|Formation + conduite du changement|—|—|18 000|18 000|
|Réserve de contingence (12 %)||||24 000|
|**Total**||||**200 000**|

**Financement :** CAPEX (build) + OPEX (run / hébergement HDS) ; cofinancement Ségur du numérique en santé à instruire.

**Go/No-Go budgétaire :** dépassement > 15 % → COPIL d'urgence + gel des fonctionnalités Could (notamment F5.3, le POC cardiologique).

### 5. Ressources internes et externes

##### Ressources humaines internes

|**Rôle**|**Personnes**|**Implication**|**Période**|
|---|---|---|---|
|DSI interne (pilote MOE)|1|60 %|Tout le projet|
|Comité projet (DAF + Médicale + Qualité)|3|20 %|Jalons + arbitrages|
|Référents par service|9|Ponctuel|Ateliers + UAT|

**Ressources externes :** prestataire de développement (à sélectionner), hébergeur HDS souverain, auditeurs (pentest, RGAA, RGPD), DPO (à désigner / externalisable), **cardiologue référent** (validation clinique du POC O4/F5.3).

**Disponibilité critique :** l'accès LDAP/annuaire (DSI) et la disponibilité des soignants pour les ateliers sont confirmés en phase de cadrage (sinon risque R-05 ci-dessous).

**SPOF évité :** l'administration ne repose plus sur un compte admin unique (fin du compte générique adm_it , cf. RM5 du CDC-F).

**Montée en compétence :** plan de formation des 250 salariés (compétences numériques hétérogènes, cf. W5 du SWOT).

**Ressources matérielles / outils :** environnements dev/staging/prod chez l'hébergeur HDS ; outils collaboratifs accessibles PSH (RGAA).

### 6. Contraintes identifiées

|**Type**|**Contrainte**|**Marge de négociation**|
|---|---|---|
|Délai|Go-live 01/01/2027|Non négociable (échéance ARS)|
|Budget|200 000 € TTC|≤ 15 % sur dérapage justifié|
|Réglementaire|HDS · RGPD art. 9 · IA Act (Annexe III pour F5.3) · Cloud Act|Aucune|
|Disponibilité|Activité de soins continue|Bascule en heures creuses|
|Technique|Coexistence avec le SI existant|Transition ~1 mois|
|Organisationnelle|Compétences numériques hétérogènes, DPO à désigner|Plan de formation obligatoire|
|Accessibilité|RGAA AA pour les services patients|Niveau A transitoire|
|(PSH)||acceptable|

_≥ 7 catégories traitées, dont la contrainte PSH explicite et les 4 contraintes légales dures._

### 7. Risques et solutions de contournement

Matrice de risques (criticité = probabilité × impact ; 🔴 élevée / 🟠 moyenne / 🟢 faible) :

|**ID**|**Risque (contextualisé)**|**P**|**I**|**Criticité**|**Stratégie**|**Solution de contournement**|
|---|---|---|---|---|---|---|
|R-01|Corruption/perte de données à la migration (Access/Excel/papier)|3|5|🔴15|Éviter|Audit qualité AS-IS + scripts de validation + double saisie 4 semaines|
|R-02|Sanction ARS avant le 01/01/2027|3|5|🔴15|Atténuer|Plan d'action ARS daté communiqué avant J1 + COPIL ARS|
|R-03|Cyber-attaque sur données de santé|3|5|🔴15|Atténuer|DLP + chiffrement + pentest avant prod + cyberassurance|
|R-04|Qualification IA Act du module cardiologique (F5.3) défavorable ou tardive|3|4|🟠12|Éviter/Transférer|Dossier de qualification + validation clinique avant tout développement ; sinon O4 reporté sans impact sur P1-P3|
|R-05|Résistance/adoption des soignants|3|4|🟠12|Atténuer|Co-conception + formation + communication renforcée|
|R-06|Retard prestataire (marché santé tendu)|2|4|🟠8|Atténuer|Clause de pénalités, double sourcing|

_Risques transverses 2026 couverts : sécurité, RGPD, accessibilité/adoption, dépendance prestataire, IA à risque élevé._

### 8. Délais de réalisation

Macro-planning : démarrage → cadrage → conception → développement (sprints) → recette + audits → go-live 01/01/2027.

|**Jalon**|**Date**|**Critère Go/No-Go**|
|---|---|---|
|J0 — Kickoff|02/2026|Note de cadrage signée DG|
|J1 — Dossier technique et opérationnel validé|04/2026|Validation DSI + DG|
|J2 — Fin conception|09/2026|Maquettes + architecture HDS validées MOA|
|J3 — Fin développement|11/2026|0 bug bloquant, ≥ 95 % tests OK|
|J4 — Recette + audits|15/12/2026|PV signé, pentest/RGAA/RGPD OK (cf. CDC technique § 11)|
|**Go-live**|**01/01/2027**|Accord COPIL, équipes formées, test PRA OK|

_Marge planning : zone tampon de ~2 semaines avant la deadline absolue._

### 9. Exigences

**Exigences de qualité mesurables.** La disponibilité du SI patients est fixée à 99,9 %, mesurée en continu — un seuil cohérent avec l'activité de soins 24/7 de la clinique (aucune fenêtre de maintenance planifiable sans risque pour le service). Le RTO en cas de sinistre est plafonné à 4 heures, condition posée dès l'objectif O3 et validée par un test PRA documenté avant le go-live. Le temps de réponse pour l'affichage du dossier patient reste sous 300 ms au percentile 95, mesuré par un outil d'APM en production — un seuil resserré par rapport au p95 < 2 secondes retenu pour les écrans critiques en général (CDC technique § 9), justifié par la fréquence d'usage de cet écran en particulier. Le délai de propagation d'une allergie ou d'une prescription entre services reste sous 5 minutes pour 99 % des événements, en écho direct à RM1 et à l'incident de transmission déjà documenté dans le dossier AS-IS. Les incidents sont traités selon leur priorité : 4 heures maximum pour un incident critique (P1), 24 heures pour un incident important (P2) — une déclinaison plus fine des niveaux d'astreinte déjà posés dans le plan de maintenance du CDC technique.

**Normes réglementaires opposables.** Le RGPD (article 9) impose une protection renforcée des données de santé : minimisation de la collecte, traçabilité complète des accès, et un délai de réponse aux demandes des personnes concernées inférieur à 25 jours. La certification HDS (article L.1111-8 du Code de la santé publique) conditionne le choix de l'hébergeur : celui-ci doit disposer d'une certification en cours de validité, couvrant explicitement les services retenus — une exigence déjà posée comme contrainte dure dans la Note de cadrage et dans RM6. L'IA Act encadre spécifiquement le module d'aide au diagnostic cardiologique (F5.3) : contrairement

à un simple outil de prévision opérationnelle, ce module relève d'un traitement à risque élevé au sens de l'Annexe III (systèmes utilisés en soins de santé), et son usage doit être formellement qualifié — puis validé cliniquement par un cardiologue référent — avant tout développement, conformément à RM7 et à la condition déjà posée sur l'objectif O4.

**Normes techniques opposables.** La sécurité des interfaces et des API suit le référentiel OWASP Top 10, sans tolérance pour une vulnérabilité critique (CVSS ≥ 9.0) au moment du go-live. Les échanges entre composants sont chiffrés en HTTPS. L'authentification s'appuie sur des jetons avec gestion des rôles métier (médecin, infirmier, administratif, logistique), en cohérence avec le modèle RBAC déjà défini dans l'architecture (Module Identité & Accès). La journalisation d'audit reste centralisée et immuable, et couvre la totalité des accès aux données de santé — condition directe de RM4 et RM5.

**Accessibilité.** Les interfaces utilisateurs respectent le référentiel RGAA au niveau AA, en application de la directive européenne sur l'accessibilité (EAA, entrée en vigueur en juin 2025) — un choix déjà justifié dans le CDC fonctionnel par l'hétérogénéité des compétences numériques du personnel (W5) et non comme une simple case réglementaire à cocher. L'audit d'accessibilité est positionné au jalon J4, avant le go-live, jamais après.

**Sobriété numérique.** L'architecture retenue suit le référentiel RGESN. Le passage à un hébergement HDS mutualisé réduit mécaniquement l'empreinte matérielle par rapport à l'infrastructure on-premise vieillissante actuelle (serveurs 2012-2016). Des règles de rétention sont fixées pour les journaux et les données d'audit, afin que leur volume — structurellement croissant puisqu'ils ne sont jamais purgés — reste maîtrisé dans la durée plutôt que découvert a posteriori.

### 10. Plan de communication

|**Audience**|**Information**|**Fréquence**|**Canal**|**Responsable**|
|---|---|---|---|---|
|COPIL (DG, DAF, DSI)|Avancement, risques, décisions|Mensuel|Réunion + CR signé|Chef de projet|
|COPIL ARS|Conformité, plan d'action|Mensuel|Réunion dédiée|DAF|
|Services / soignants|Avancement, ateliers, formation|Bi-mensuel|Atelier + démo|MOA|
|Prestataire|Production, points bloquants|Hebdomadaire|Visio + ticketing|Chef de projet|
|Cardiologue référent|Avancement qualification et validation du POC F5.3|Selon jalon P4|Réunion dédiée|DSI|
|Patients|Mise en service|Au go-live|Affichage|Communicatio|
|(bénéficiaires)|||accessible|n|

## II. Cahier de charge fonctionnel

### 1. Préambule — Contexte fonctionnel

La Clinique du Mont Vert est un établissement de santé privé de 250 salariés, 180 lits et environ 350 patients par semaine. Son système d’information repose aujourd’hui sur des outils hétérogènes — Excel, Access, emails, documents papier et partages réseau — qui isolent les services et rendent l’information difficile à centraliser et à fiabiliser. Cette fragmentation entraîne des erreurs opérationnelles (chambres, prescriptions, stocks, allergies), des temps d’attente élevés et des risques importants pour la sécurité et la conformité des données.

À cela s’ajoutent une infrastructure vieillissante et plusieurs faiblesses de cybersécurité : droits d’accès trop larges, absence de MFA, segmentation réseau insuffisante, sauvegardes sans site de secours, absence de GED et de traçabilité suffisante des accès aux données sensibles.

Le projet répond donc à un triple enjeu : sécuriser et moderniser le SI, fiabiliser la circulation de l’information entre les services et optimiser les processus internes. Il s’inscrit dans la vision de la Direction : « passer d’une gestion fragmentée et réactive à une gestion centralisée, prédictive et sécurisée », avec une première mise en service prévue au 1er janvier 2027 et un budget de 200 000 € TTC.

### 2. Recueil des besoins — outils et techniques

Le recueil des besoins repose sur une approche croisée associant les différents niveaux de l’organisation : direction, métiers, utilisateurs, informatique et conformité. L’objectif est de distinguer les besoins exprimés des besoins identifiés à partir de l’observation des processus et de l’analyse de l’existant.

#### 2.1. Cartographie des parties prenantes

La cartographie distingue les acteurs qui décident, utilisent, apportent leur expertise ou contrôlent la conformité du projet.

|**Catégorie**|**Acteur(s)**|**Pouvoir**|**Intérêt**|**Positionnement**|
|---|---|---|---|---|
|Décideurs / sponsor|Direction Générale, DAF|Élevé|Élevé|Engager|
|Utilisateurs finaux|Médecins, infirmiers, accueil, cuisine, RH, entretien, informatique, parc automobile|Faible à moyen|Élevé|Coconcevoir / informer|
|DSI / experts techniques|Responsable informatique, prestataires techniques|Moyen|Élevé|Impliquer|
|Régulateurs / conformité|ARS, DPO|Élevé|Élevé|Satisfaire|
|Prestataires existants / futurs|Fournisseurs logiciels, hébergeur, intégrateurs|Moyen|Moyen à élevé|Consulter|
|Bénéficiaires|Patients (~350/semaine)|Faible|Élevé|Prendre en|
|indirects||||compte|

Les patients ne sont pas des utilisateurs directs du futur SI dans la première phase, mais leurs besoins sont intégrés à travers les exigences de qualité, de sécurité et de fluidité du parcours patient. Les prestataires futurs ne peuvent pas encore être interrogés nominativement, car ils seront sélectionnés dans le cadre du projet.

#### 2.2. Techniques de recueil (3 complémentaires + analyse documentaire)

|**Partie prenante / source**|**Objectif**|**Technique**|**Charge indicative**|
|---|---|---|---|
|Direction Générale / DAF|Vision stratégique, budget, priorités, arbitrages|Entretien semi-directif|1 h par personne|
|Médecins, infirmiers, accueil, cuisine|Identifier les difficultés quotidiennes, les besoins interservices et les risques liés à la circulation de l'information|Ateliers de coconception|2 h par service|
||Identifier les pratiques réelles et les besoins implicites|Observation / shadowing|1 j par service|
|Responsable informatique|Contraintes techniques, sécurité, infrastructure et exploitation|Entretien + atelier technique|3 h|
|Qualité / conformité|RGPD, recommandations ARS, exigences de traçabilité|Analyse documentaire|1 j|
|Existant documentaire|Identifier les incidents, risques, contraintes et applications existantes|Analyse documentaire|1–2 j|
|Solutions comparables|Calibrer les fonctionnalités et les orientations techniques|Benchmark|2–3 j|

**Justification du choix :** les entretiens semi-directifs permettent d'obtenir une vision approfondie des objectifs et contraintes des décideurs et experts. Les ateliers permettent de confronter les besoins des différents services et de faire émerger les problématiques

transverses. Le shadowing complète ces deux approches en révélant les pratiques informelles et les besoins qui ne sont pas nécessairement formulés par les utilisateurs.

L’analyse documentaire constitue une quatrième source de recueil particulièrement importante pour Mont Vert : le dossier technique décrit l’architecture et les faiblesses de l’AS-IS, tandis que le projet fournit les besoins exprimés par les services, le registre des cinq incidents et les recommandations de l’ARS.

Le benchmark de solutions de SI de santé et de solutions d’hébergement sécurisées permettra ensuite de confronter les besoins recueillis aux pratiques et fonctionnalités disponibles sur le marché. Il servira notamment à éviter de définir des exigences uniquement à partir des limites de l’existant.

#### 2.3. Traçabilité

Le recueil des besoins est tracé afin de garantir la correspondance entre les besoins identifiés, les exigences fonctionnelles et les décisions du projet.

La traçabilité repose sur :

- une liste nominative des personnes consultées, avec leur fonction, la date, la durée et la technique utilisée ;

- les comptes rendus des entretiens et ateliers ;

- la grille d’entretien utilisée ;

- les observations terrain et leurs synthèses ;

- l’analyse du dossier technique, du registre des incidents et du rapport ARS ;

- une distinction entre besoins exprimés par les parties prenantes et besoins inférés par l’équipe projet ;

- une synthèse des besoins soumise à validation de la Direction et des représentants métiers.

Chaque besoin retenu dans le CDC fonctionnel devra ainsi pouvoir être relié à une source : partie prenante, observation, incident, exigence réglementaire ou analyse de l’existant.

Les populations non directement interrogées lors du recueil initial — notamment les patients et les futurs prestataires — sont prises en compte par analyse indirecte et feront l’objet d’une validation ou d’un complément lors des phases concernées.

### 3. Analyse de la problématique

L’analyse de la problématique repose sur deux méthodes complémentaires. La matrice SWOT permet d’identifier les forces et les faiblesses internes de la clinique, ainsi que les opportunités et les menaces de son environnement. L’analyse PESTEL permet ensuite d’étudier les principaux facteurs externes qui peuvent influencer le projet : politiques, économiques,

sociétaux, technologiques, environnementaux et légaux. Dans le secteur de la santé, les contraintes légales et réglementaires sont particulièrement importantes et doivent être prises en compte dès la conception du projet.

#### 3.1. SWOT 5×5

||**Forces (S)**|**Faiblesses (W)**|
|---|---|---|
|**Interne**|S1. Soutien Direction + budget voté S2. DSI interne opérationnelle S3. Diagnostic ARS déjà réalisé S4. Culture qualité installée (ISO) S5. Image et ancrage régional positifs|W1. SI en silos, 0 GED W2. Dette technique critique W3. Sécurité déficiente W4. Pas de PRA / continuité non testée W5. Compétences numériques hétérogènes|
||**Opportunités (O)**|**Menaces (T)**|
|**Externe**|O1. IA prédictive O2. Subventions Ségur du numérique O3. Différenciation par l'innovation O4. Marché HDS souverain mature O5. Interopérabilité écosystème santé|T1. Sanction ARS/CNIL T2. Cyber-attaque secteur santé T3. Cloud Act T4. IA Act T5. Marché développeurs tendu|

#### 3.2. Lecture croisée

Parmi tous les croisements possibles d'un SWOT 5×5, quatre paires ont été retenues sur la base de leur gravité et de leur levier d'action. Chacune déclenche une décision déterminante pour le projet.

|**Quadrant Croisement**|**Enseignement**|**Décision**|
|---|---|---|

|**W × T** (vulnérabilité critique)|W3 Sécurité déficiente × T2 Cyber-attaque secteur santé|L'exposition est maximale : Exchange 2013 non maintenu avec TLS 1.0 actif, VPN et OWA sans MFA, comptes d'administration génériques partagés, USB non bloqués (pertes déjà constatées) — dans un secteur particulièrement ciblé par les cyberattaques, chacune de ces failles est une porte d'entrée déjà identifiée.|DLP + MFA + chiffrement = Must non négociable, priorité maximale|
|---|---|---|---|
|**W × O**(levier le plus puissant)|W4 Pas de PRA / continuité non testée × O4 Marché HDS souverain mature|L'absence totale de site de secours (RTO actuel estimé 24-72h) est une vulnérabilité critique en soi ; la maturité du marché des hébergeurs HDS souverains permet de la corriger et, dans le même mouvement, de répondre aux exigences légales de souveraineté — un seul chantier résout trois problèmes distincts.|Migration HDS = jalon prioritaire — résout PRA + souveraineté + conformité légale simultanément|
|**S × T** (protection)|S3 Diagnostic ARS déjà réalisé × T1 Sanction ARS/CNIL|L'audit de non-conformité a déjà été fait par l'ARS elle-même : la clinique n'a pas à financer un diagnostic externe, elle peut directement transformer ce constat en plan d'action documenté — ce qui change la posture d'une réaction sous contrainte à une démarche pilotée.|Plan d'action daté sur les recommandations ARS, communiqué en amont — le rapport sert de bouclier plutôt que de charge|
|**S × O** _(offensif)_|S2 DSI interne opérationnelle × O1 IA prédictive|La DSI interne peut piloter un premier POC d’IA à partir des données déjà disponibles. En cardiologie, l’objectif est d’estimer la probabilité de certaines pathologies à partir des données du patient (ECG, examens, antécédents, etc.).|Lancer un POC de modèle prédictif en cardiologie, limité à quelques pathologies et utilisé uniquement comme**aide à l’évaluation médicale**. Vérifier les exigences de l’IA Act avant tout déploiement en production.|

Les 4 paires retenues laissent quelques angles morts. On a choisi les 3 plus significatifs : le facteur humain (W5 non mobilisé), le levier budgétaire de la Direction (S1 non mobilisé), et le risque d'un SI centralisé mais isolé de l'écosystème de santé (W1 non croisé avec une opportunité externe). Trois croisements complémentaires couvrent ces angles, en renforçant les 4 axes prioritaires déjà retenus.

|Quadrant|Croisement|Enseignement|Décision|
|---|---|---|---|
|**W × T** (vulnérabilité critique — facteur humain)|W5 Compétences numériques hétérogènes × T5 Marché développeurs tendu|Le risque n'est pas seulement l'adoption difficile par un personnel peu formé (W5) — c'est aussi l'impossibilité de recruter/retenir en interne des profils IT qualifiés pour maintenir le nouveau SI dans la durée, dans un marché où les développeurs et experts santé sont rares. Un SI trop complexe accroît une double dépendance : aux prestataires externes et à la bonne volonté du personnel.|Prioriser un SI simple d'usage (ergonomie, formation intégrée) et sécuriser contractuellement la maintenance externe (clause de réversibilité) — pas seulement former les utilisateurs|
|**S × O**(levier financier non exploité)|S1 Soutien Direction + budget voté × O2 Subventions Ségur du numérique|Le budget de 200 000 € TTC est plafonné et l'échéance serrée ; un cofinancement Ségur permettrait soit d'élargir le périmètre fonctionnel (ex. inclure le POC IA diagnostique dès la phase 1), soit de sécuriser une marge de manœuvre budgétaire sans dépassement du plafond voté.|Instruire un dossier de cofinancement Ségur en parallèle du lancement du projet, avant l'arbitrage final du périmètre P1/P2|
|**W × O**(levier technique — risque d'isolement)|W1 SI en silos / dette technique × O5 Interopérabilité écosystème santé (DMP, Mon Espace Santé)|Remplacer le SI existant par un nouveau système toujours fermé recréerait un silo isolé du reste de l'écosystème national de santé. L'opportunité n'est pas seulement de centraliser en interne, mais de concevoir nativement le SI pour qu'il communique avec le DMP et Mon Espace Santé dès la conception — sinon un second chantier d'interopérabilité sera nécessaire plus tard, à un coût supérieur.|Intégrer une exigence d'interopérabilité (API DMP/INS) dans le CDC technique dès la phase 1, pas en lot différé|

#### 3.3. PESTEL — environnement réglementaire (secteur santé)

|**Dimension**|**Élément de contexte — Clinique du Mont Vert**|
|---|---|
|**P**olitique|Programme Ségur du numérique en santé (feuille de route nationale, financements dédiés) ; politique de l'ARS de renforcement de la cybersécurité des établissements (rapport d'alerte déjà reçu)|
|**É**conomique|Pression sur les coûts de fonctionnement (gaspillage alimentaire ~20 %, maintenance réactive, ressaisies multiples) ; concurrence accrue (nouvelle clinique à 30 km)|
|**S**ociétal|Croissance de la demande en orthopédie/cardiologie (vieillissement de la population) ; attentes patients pour un parcours fluide (attente accueil actuelle : 1h15) ; hétérogénéité numérique du personnel|
|**T**echnologique|IA prédictive en cardiologie (aide à l'évaluation du risque de pathologies à partir des données patient) ; offres HDS souverain matures ; interopérabilité DMP / Mon Espace Santé|
|**E**nvironnemental|Sobriété numérique (Green IT) — remplacement de serveurs on-premise vieillissants (2012-2016) ; réduction du gaspillage alimentaire (volet RSE)|
|**L**égal|RGPD art. 9 (données de santé = catégorie particulière) ; obligation d'hébergement HDS ; IA Act (composante IA à qualifier — risque élevé, Annexe III) ; Cloud Act (exclusion des hébergeurs soumis au droit US)|

#### 3.4. Axes stratégiques

**5 axes stratégiques** , agrégés à partir des décisions ci-dessus et des autres items du SWOT/PESTEL non repris dans les 4 croisements retenus (traçabilité) :

|**Axe**|**Intitulé**|**Priorité**|**Source**|
|---|---|---|---|
|**Axe 1**|Conformité réglementaire (RGPD art. 9 + suivi ARS + cadre légal HDS/Cloud Act)|**Must P1**|S×T (S4×T1), dimension Légal du PESTEL|
|**Axe 2**|Consolidation / unification du SI (GED + annuaire, résorption des silos)|**Must P1**|W1, dimension Économique (ressaisies)|
|**Axe 3**|Cybersécurité défensive (DLP, MFA, chiffrement, segmentation)|**Must P1**|W×T (W3×T2)|
|**Axe 4**|Opportunité IA qualifiée : prédiction du risque de pathologies cardiaques à partir des données patient, dans le respect du cadre de l’IA Act.|**Should / Could**|S×O (S2×O1), T4|
|**Axe 5**|Souveraineté et continuité (HDS souverain, PRA, RTO cible)|**Must P1**|W4×O4, T3|

#### 3.5. Alignement stratégie ↔ objectifs projet

|**Ambition Direction**|**Objectif projet**|**Indicateur cible**|
|---|---|---|
|Sécuriser et moderniser le SI (conformité RGPD/cybersécurité)|O1 Conformité & sécurité|0 non-conformité ARS résiduelle · axe 1 + axe 3 couverts|
|Améliorer la qualité des soins et la satisfaction patient|O2 Coordination & qualité|Attente accueil < 30 min (vs 1h15 actuel) · 0 incident de transmission d'information (allergies, chambres, prescriptions)|
|Sécuriser la continuité d'activité (SI disponible 24/7)|O3 Continuité & souveraineté|RTO < 4h via hébergement HDS souverain + PRA testé (vs 24-72h actuel)|
|Innover dans la prise en charge des patients|O4 IA prédictive en cardiologie|Évaluation de la probabilité de certaines pathologies cardiaques à partir des données disponibles sur le patient|
|Passer d'une gestion fragmentée à une gestion centralisée|O5 Unification du SI|100 % des 9 services sur un socle SI commun (GED + annuaire unique)|

### 4. Objectifs SMART & périmètre

#### 4.1. Objectifs SMART

Cinq objectifs sont retenus — le haut de la fourchette recommandée (3 à 5), justifié par la densité réglementaire du secteur santé et la largeur du diagnostic AS-IS. Chacun est directement issu des axes stratégiques du SWOT/PESTEL croisé (section 2.4).

|**# Objectif SMART**|**Mesure / cible**|**Échéance**|
|---|---|---|

|**O1**|Conformité & sécurité|0 non-conformité majeure ARS résiduelle ; 0 vulnérabilité critique (CVSS ≥ 9.0) sur le SI patients, confirmé par audit externe|01/01/2027 (condition de mise en service)|
|---|---|---|---|
|**O2**|Coordination & qualité de soin|Réduire l'attente à l'accueil à moins de 30 min (vs 1h15 actuellement) ; 0 incident de transmission d'information (allergies, chambres, prescriptions) par mois|30/06/2027 (go-live + 6 mois)|
|**O3**|Continuité & souveraineté|RTO du SI patients < 4h via hébergement HDS souverain (vs 24-72h actuellement) ; 1 test de PRA réussi|01/01/2027|
|**O4**|IA prédictive en cardiologie _(conditionnel)_|POC fonctionnel d'évaluation de la probabilité de certaines pathologies cardiaques à partir des données patient (ECG, examens, antécédents), utilisé exclusivement comme aide à l'évaluation médicale — sous réserve de qualification IA Act (risque élevé, Annexe III) et validation clinique préalable|31/12/2027|
|**O5**|Unification du SI & dématérialisation|100 % des 9 services raccordés à une GED unifiée et à un annuaire consolidé ; > 90 % de dématérialisation à M+3|01/01/2027|

**Traçabilité :** O1 ← W3×T2 (croisement vulnérabilité critique), dimension Légal du PESTEL · O2 ← W1, risque de transmission d'allergie vitale · O3 ← W4×O4 (croisement PRA/HDS), T3 (Cloud Act) · O4 ← S2×O1 (croisement offensif SWOT), T4 (IA Act) · O5 ← W1, vision de la Direction (préambule).

**Point de vigilance explicite sur O4** — contrairement à un module d'aide logistique (occupation des lits, prévisions repas), une IA d'aide au diagnostic cardiologique relève d'un traitement à **risque élevé** au sens de l'AI Act (Annexe III, systèmes utilisés en soins de santé). Sa condition n'est donc pas seulement technique (qualification réglementaire) mais aussi clinique (validation par un cardiologue référent avant toute mise à disposition). Cette condition doit rester explicitement écrite dans tout document dérivé — jamais effacée au profit d'une formulation simplifiée.

La conformité RGAA AA (accessibilité) et l'hébergement HDS sont traités comme contraintes transversales (sections 9 et 11), pas comme objectifs isolés — ils conditionnent la réalisation de plusieurs objectifs ci-dessus plutôt que de constituer un objectif à part entière.

#### 4.2. Périmètre

##### In-scope — 8 chantiers fonctionnels :

1. **Socle infrastructure & réseau** : migration hors Windows Server 2012 R2 / Exchange 2013 / TLS 1.0, segmentation VLAN stricte (fin des ACL ANY→ANY)

2. **Identités fédérées** : annuaire AD consolidé, intégration des 12 MacBooks, suppression du compte générique adm_it , MFA

3. **Cybersécurité défensive** : DLP, chiffrement des données patients, sensibilisation phishing

4. **Hébergement HDS souverain + continuité** : migration vers hébergeur certifié UE, PRA documenté et testé (RTO < 4h)

5. **GED unifiée** : gestion documentaire inter-services des informations patient

6. **Coordination de soin** : affectation chambre/lit en temps réel, routage nominatif des prescriptions, transmission des allergies, file d'attente numérique

7. **POC IA prédictive en cardiologie** _(conditionnel — cf. O4)_ : évaluation de la probabilité de pathologies cardiaques à partir des données patient, en aide à l'évaluation médicale uniquement

8. **Supervision & pilotage** : tableau de bord conformité + indicateurs d'usage

##### Out-of-scope explicite :

|**Exclusion**|**Justification**|
|---|---|
|Assistants vocaux NLP|V2 — après validation V1, gain non chiffré à ce stade|
|Détection d'anomalies par IA (doublons, données incohérentes)|V2 — couplée à la GED une fois stabilisée|
|Hébergeurs hyperscalers US / cloud non-souverain|Exclusion formelle — risque Cloud Act sur données de santé|
|Inventaire / remplacement des équipements biomédicaux IoT|Cadrage cybersécurité distinct — à traiter hors budget V1 (~30 équipements)|
|Renouvellement complet du parc utilisateur|Hors enveloppe 200 k€ — traité au fil de l'eau par la DSI|
|Déploiement en production du module IA cardiologique sans validation clinique et qualification AI Act complète|Le POC (chantier 7) reste un outil d'aide à l'évaluation, jamais un outil de décision autonome — tant que la qualification réglementaire et la validation médicale ne sont pas actées|

**Phasage V1 / V2 :** V1 = chantiers 1 à 6 + POC IA cardiologique (7, conditionnel) ; V2 (selon ROI et qualification réglementaire) = NLP, détection d'anomalies, et toute extension du périmètre IA au-delà du POC initial.

### 5. Définition du besoin — arbre fonctionnel, user stories, règles métier

#### 5.1. Arbre fonctionnel

F1 — S'authentifier et accéder selon son rôle

- F1.1 — Se connecter via une identité fédérée (AD consolidé)

- F1.2 — MFA pour les comptes à privilèges et l'accès distant

- F1.3 — Tracer et chiffrer tout accès aux données patients

- F3 — Coordonner l'information de soin (cœur du dossier patient)

- F3.3 — Partager le dossier patient entre services autorisés, selon habilitation

- F3.1 — Saisir et propager une allergie patient (Accueil → médecin → cuisine)

- F3.2 — Router une prescription nominativement à l'infirmier responsable

- F2 — Suivre le patient à travers les étapes de sa prise en charge

- F2.1 — Enregistrer une admission (accueil)

- F2.2 — Affecter chambre / lit en temps réel (statut libre/occupé/à nettoyer)

- F2.3 — Gérer la file d'attente numérique de l'accueil

- F4 — Gérer les documents (GED unifiée)

- F4.1 — Numériser / déposer un document patient ou RH

- F4.2 — Rechercher et consulter selon habilitation

- F4.3 — Dématérialiser les échanges inter-services

- F5 — Gérer la logistique et l'aide à la décision (conditionnel)

- F5.1 — Suivre les stocks (cuisine, consommables) en temps réel

- F5.2 — Planifier les repas

- F5.2bis — Réserver un véhicule

- F5.3 — Assistant IA d'aide au diagnostic cardiologique (ECG) — Could, conditionnel F6 — Sécuriser, sauvegarder & superviser

- F6.1 — Prévenir la fuite de données (DLP)

- F6.2 — Sauvegarder hors-site + exécuter le PRA (RTO < 4h)

- F6.3 — Superviser l'état du SI et des accès

- F7 — Administrer & piloter

- F7.1 — Gérer les comptes, rôles et habilitations (0 compte générique)

- F7.2 — Paramétrer les services et référentiels

- F7.3 — Consulter le tableau de bord conformité & usage

- F7.4 — Gérer les tickets informatiques

- F8 — Administrer les ressources humaines

- F8.1 — Dématérialiser les dossiers du personnel

- F8.2 — Gérer les plannings et absences

F8.3 — Traiter les droits RGPD des salariés

#### 5.2. User stories clés

##### US-F1.1 — Authentification par identité fédérée.

_« En tant qu'utilisateur du SI, je veux me connecter avec mon identité professionnelle unique afin d'accéder uniquement aux fonctions et données correspondant à mon rôle. »_ Critères : un compte = une personne physique identifiée ; aucun compte générique ou partagé ; droits déterminés par le rôle métier.

##### US-F3.3 — Partage du dossier patient selon habilitation.

_« En tant que professionnel de santé, je veux consulter le dossier d'un patient afin de disposer de l'historique nécessaire à ma décision, en ne voyant que ce qui relève de mon rôle. »_ Critères : le médecin a accès en lecture/écriture complète ; l'infirmier accède aux soins et observations ; l'accueil accède à l'admission et aux allergies ; chaque consultation est tracée (lien F1.3) ; un accès hors habilitation est refusé et journalisé.

##### US-F2.2 — Statut de chambre en temps réel.

_« En tant qu'agent d'accueil, je veux voir le statut réel des chambres (libre / occupée / à nettoyer) afin de ne jamais affecter une chambre encore occupée. »_ Critères : statut partagé en temps réel Accueil ↔ Entretien ; affectation d'une chambre « occupée » techniquement impossible (RM2, cf. incident chambre 112).

##### US-F3.1 — Transmission d'une allergie.

_« En tant qu'agent d'accueil ou médecin, je veux saisir l'allergie d'un patient afin qu'elle soit visible par la cuisine et l'infirmier avant le premier repas. »_

Critères : propagation en moins de 5 minutes ; aucun repas validé sans contrôle préalable des allergies (RM1).

##### US-F5.3 — Aide à l'évaluation du risque cardiologique.

_« En tant que médecin cardiologue, je veux consulter une estimation du risque de pathologie cardiaque calculée à partir du dossier du patient (ECG, examens, antécédents) afin d'appuyer mon évaluation clinique, sans qu'elle ne remplace mon jugement. »_

Critères : résultat présenté comme probabilité indicative, jamais comme diagnostic ; aucune action automatique déclenchée ; module activé uniquement après qualification IA Act (risque élevé, Annexe III) et validation par un cardiologue référent.

#### 5.3. Règles métier

|**#**|**Règle**|
|---|---|
|RM1|Une allergie saisie est propagée au dossier et visible médecin + cuisine en < 5 min ; pas de validation repas sans contrôle allergies|
|RM2|Le statut chambre/lit est partagé en temps réel Accueil ↔ Entretien ; affectation d'une chambre occupée interdite|
|RM3|Une prescription est routée nominativement à l'infirmier responsable du patient|
|RM4|Tout accès aux données patients est tracé (journalisé) et chiffré|
|RM5|0 compte générique : toute action sous identité nominative (fin de adm_it)|
|RM6|Les données de santé sont hébergées exclusivement chez un HDS souverain UE|
|RM7|Le module IA d'aide au diagnostic cardiologique (F5.3) constitue un traitement à risque élevé au sens de l'AI Act (Annexe III) ; son activation est conditionnée à une qualification réglementaire complète et une validation clinique préalable — il ne se substitue jamais au jugement médical|

### 6. Principes directeurs & choix de solution

#### 6.1. Principes directeurs fonctionnels

- **La sécurité et la conformité priment sur toute autre considération** — aucune fonctionnalité, aussi utile soit-elle, n'est livrée si elle compromet la protection des données de santé.

- **Le dossier patient est l'objet central du système** — chaque fonctionnalité s'organise autour de sa création, sa consultation et sa mise à jour, plutôt qu'autour de silos par service.

- **Les workflows de Mont Vert sont spécifiques, pas génériques** — la propagation d'une allergie en moins de 5 minutes, le routage nominatif d'une prescription, ou le POC d'aide au diagnostic cardiologique répondent à des incidents réels et à une opportunité SWOT propres à cette clinique, pas à un besoin standard du secteur.

- **Simplicité d'usage pour des compétences numériques hétérogènes** — le système doit rester utilisable par un personnel allant du médecin à l'agent d'entretien.

- **Aucune automatisation ne remplace le jugement humain** — en particulier pour toute aide à la décision médicale.

- **Maîtrise et souveraineté du système** — la clinique garde le contrôle total de son code, de ses données et de sa trajectoire d'évolution, plutôt que de dépendre de la feuille de route d'un éditeur tiers.

- **Sobriété budgétaire** — chaque choix est arbitré sous la contrainte des 200 000 € et de l'échéance du 1er janvier 2027.

#### 6.2. Comparaison du type de solution (critères pondérés)

Avant de choisir une architecture, il faut trancher le type de solution : développement sur mesure, progiciel santé du marché, ou SaaS hyperscaler. Les critères sont pondérés, et deux critères discriminants sont ajoutés pour le secteur santé : souveraineté/HDS et conformité réglementaire.

|**Critère (pondération)**|**Développement spécifique**|**Progiciel santé intégré (HDS souverain)**|**SaaS santé hyperscaler US**|
|---|---|---|---|
|Adéquation besoins métier (25 %)|★★★★★|★★★|★★|
|Coût acquisition (15 %)|★★★|★★★★|★★★★|
|Coût maintenance (15 %)|★★★|★★★|★★★★|
|Délai de mise en œuvre (15 %)|★★★|★★★|★★★★|
|Souveraineté / HDS (15 %)|★★★★★|★★★★|★|
|Conformité (RGPD/HDS/IA Act) (15 %)|★★★★|★★★★|★★|
|**Score pondéré**|**3,95**|**3,45**|**2,75**|
|Décision|✅ **Retenu**|Écarté|Écarté|

##### Calcul du score retenu (développement spécifique) :

0,25×5 + 0,15×3 + 0,15×3 + 0,15×3 + 0,15×5 + 0,15×4 = 3,95

**Argumentaire.** Le développement spécifique l'emporte sur deux critères déterminants et pondérés à 25 % et 15 % : l' **adéquation aux besoins métier** et la **souveraineté** . Les progiciels santé du marché couvrent bien les fonctions génériques (dossier patient, admission), mais

aucun n'est conçu pour les workflows propres à Mont Vert identifiés dans le SWOT — la propagation d'allergie en moins de 5 minutes avec blocage automatique en cuisine (RM1), ou le POC d'aide au diagnostic cardiologique (Axe 4, O4) — qui nécessiteraient de toute façon un développement complémentaire coûteux et fragiliserait la cohérence du système autour d'un cœur propriétaire non modifiable. Le développement spécifique offre également un contrôle total sur l'hébergement et le code, écartant tout risque de dépendance à la feuille de route d'un éditeur tiers — un point renforcé par la disponibilité d'une **DSI interne opérationnelle (S2)** capable de piloter la maîtrise d'œuvre.

Le SaaS hyperscaler US est écarté sans ambiguïté : sa faible note en souveraineté (★) reflète une incompatibilité de principe avec le Cloud Act (T3) sur des données de santé, quel que soit son avantage sur le coût ou le délai.

**Condition de remise en cause.** Cette décision suppose que la DSI interne puisse effectivement absorber la charge de développement dans le calendrier imparti. Si le marché des développeurs et experts santé reste aussi tendu que le signale la menace T5 (SWOT, croisement W5×T5), le recours à un prestataire externe en renfort — piloté par la DSI, sans changer le type de solution retenu — est la voie de correction prévue, plutôt qu'un basculement vers un progiciel qui remettrait en cause l'ensemble de l'architecture déjà validée (ADR-002 à ADR-004).

### 7. Matrice priorité × faisabilité (MoSCoW)

|**Code**|**Fonctionnalité**|**MoSCoW**|**Faisabilité**|**Justification**|
|---|---|---|---|---|
|F1.1–F1.3|Authentification, MFA, traçabilité|Must|Élevée|Repose sur l'AD existant et des briques standards (Module Identité & Accès)|
|F2.1–F2.3|Admission, chambre, file d'attente|Must|Élevée|Périmètre fonctionnel classique, bien cadré par les incidents AS-IS|
|F3.1–F3.3|Allergies, prescriptions, dossier patient|Must|Moyenne|Complexité liée au temps réel multi-service (< 5 min) et au routage nominatif|
|F4.1–F4.3|GED unifiée|Must|Moyenne|Nécessite la création d'un schéma dédié, non encore stabilisé dans l'architecture|
|F5.1|Suivi des stocks|Must|Élevée|Fonction autonome, peu de dépendances|
|F5.2 / F5.2bis|Repas / véhicules|Should|Élevée|Fonctions indépendantes, faible risque technique|
|F5.3|Assistant IA diagnostic cardiologique (ECG)|Could|Faible|Conditionnée à une qualification réglementaire lourde et une baseline de données ECG à constituer|
|F6.1–F6.3|DLP, PRA, supervision|Must|Moyenne|PRA et hébergement HDS dépendent du choix du prestataire (délai hors contrôle direct)|
|F7.1–F7.4|Administration, référentiels, conformité, tickets|Must / Should|Élevée|Fonctions d'administration standard|
|F8.1–F8.3|RH dématérialisée|Should|Élevée|Périmètre limité, peu d'interdépendances|

### 8. KPI projet & produit

8.1. KPI produit (preuve de l'atteinte des objectifs)

|**Objectif**|**KPI**|**Cible**|**Source de mesure**|
|---|---|---|---|
|O1|Nombre de non-conformités majeures ARS résiduelles|0|Audit RGPD/HDS du 15/12/2026|
|O1|Vulnérabilités critiques ouvertes (CVSS ≥ 9.0)|0|Pentest du 10/12/2026|
|O2|Temps d'attente moyen à l'accueil|< 30 min|Horodatage F2.3|
|O2|Incidents de transmission d'information par mois|0|Journal d'incidents, lien RM1/RM2/RM3|
|O3|RTO mesuré lors du test de PRA|< 4h|Test PRA du 05/01/2027|
|O4|Sensibilité/spécificité du modèle sur jeu de validation|Seuils définis avec le cardiologue référent|Rapport de qualification IA Act|
|O5|Part des 9 services raccordés à|100 %|Suivi déploiement|
||la GED||F4.1–F4.3|
|O5|Taux de dématérialisation|> 90 % à M+3|Volumétrie GED vs papier résiduel|

#### 8.2. KPI projet (COPIL, à seuils d'action)

|**KPI**|**Seuil d'alerte**|**Action déclenchée**|
|---|---|---|
|Avancement budgétaire vs planifié|Écart > 10 %|Revue COPIL immédiate|
|Respect des jalons de phase (P1→P4)|Retard > 2 semaines|Plan de rattrapage exigé|
|Risques🔴non mitigés à la date prévue (RT-1, RT-2)|Toute occurrence|Escalade Direction Générale|
|Taux de couverture des tests automatisés|< 80 %|Blocage de mise en production (cf. CDC technique, § CI/CD)|
|Nombre de non-conformités RGAA détectées en audit|> 0 bloquante|Correction avant go-live|

### 9. Étapes d'implémentation priorisées (paliers de valeur)

**Clarification terminologique** — trois niveaux de granularité distincts sont utilisés dans ce document et dans le CDC technique, à ne pas confondre :

- **Palier** : un incrément de valeur métier livré à l'utilisateur final (ex. « le personnel peut désormais s'authentifier de façon sécurisée »). C'est le niveau de ce chapitre 8.

- **Lot** : un ensemble de fonctionnalités techniques nécessaires pour réaliser un palier (ex. le lot « Identité & Accès » regroupe F1.1, F1.2, F7.1).

- **Sprint** : l'unité d'exécution de deux semaines à l'intérieur d'un lot, propre à la méthode de conduite retenue (cf. CDC technique § 10.4).

Un palier peut contenir plusieurs lots, et un lot se réalise sur plusieurs sprints. Le palier est ce qui est communiqué à la Direction et aux utilisateurs ; le sprint reste un outil interne à l'équipe de développement.

|**Palier**|**Valeur livrée**|**Codes CDC-F Jalon**|
|---|---|---|

|P1 — Accès sécurisé|Le personnel se connecte de façon sécurisée, avec des droits conformes à son rôle|F1.1–F1.3, F7.1|T1 2026|
|---|---|---|---|
|P2 — Dossier patient vivant|L'Accueil, le Médecin et l'Infirmier créent, consultent et font vivre un dossier patient unique et partagé|F2.1–F2.3, F3.1–F3.3|T2 2026|
|P3 — Fonctions complémentaires|GED, logistique, supervision et RH deviennent opérationnels, sans bloquer le socle déjà livré|F4.1–F4.3, F5.1–F5.2bis, F6.1–F6.3, F7.2–F7.4, F8.1–F8.3|T3–T4 2026|
|P4 — Aide au diagnostic cardiologique (conditionnel)|Le médecin cardiologue dispose d'une estimation de risque en appui de son évaluation|F5.3|Non daté, conditionné (O4)|

### 10. Exigences non-fonctionnelles (chiffrées et testables)

|**Catégorie**|**Exigence**|**Cible mesurable**|
|---|---|---|
|Disponibilité|Le SI patients reste accessible en continu|99,9 % (mesuré en continu)|
|Performance|Temps de réponse des écrans critiques (dossier patient, admission)|p95 < 2 secondes|
|Continuité|Reprise après sinistre|RTO < 4h, RPO < 1h|
|Propagation de l'information critique|Allergie saisie visible par la cuisine et l'infirmier|< 5 minutes|
|Sécurité|Chiffrement des données de santé au repos et en transit|Chiffrement au repos systématique ; TLS 1.3 exclusivement|
|Authentification|Accès distants et comptes à privilèges|100 % sous MFA|
|Accessibilité|Conformité aux écrans les plus utilisés (admission, dossier, prescription)|RGAA niveau AA|
|Traçabilité|Accès aux données patients|100 % journalisés, rétention ≥ 12 mois|
|IA (conditionnel)|Aide au diagnostic cardiologique|100 % des résultats accompagnés d'une validation médecin tracée ; aucune décision automatique|

### 11. Données et flux — niveau métier

Vue simplifiée, au niveau métier (sans détail technique de schéma), des objets manipulés par le SI et de leurs relations :

Patient ──effectue──< Séjour (Admission) >──occupe (si hospitalisation)── Chambre │

└──possède──< Dossier médical │

├──contient──< Allergie ──détermine──< Régime alimentaire

├──contient──< Prescription ──routée vers── Infirmier responsable

├──contient──< Observation / Historique

└──contient──< ECG / Examens / Antécédents ──évalué par (conditionnel)── Assistant IA cardiologique ──validé par── Médecin cardiologue

Service ──dépose / partage──< Document (GED)

Séjour ──génère (Should)──< Besoin (repas / véhicule)

Personnel ──authentifié par── Identité fédérée (AD consolidé, MFA)

Personnel ──accède selon── Rôle / Habilitation

**Lecture** : le dossier médical reste l'objet central, comme établi en section 4. La branche IA (F5.3) est directement rattachée au dossier médical — elle en lit le contenu (ECG, examens, antécédents) et produit un résultat qui retourne obligatoirement vers le médecin, jamais vers une action automatique.

## III. Cahier de charge technique

### 1. Préambule — rappel du cadre

La Clinique du Mont Vert (établissement de santé privé MCO, 250 salariés, 180 lits, ~350 patients/sem., 9 services) engage la modernisation d'un SI fragmenté (outils hétérogènes, absence de GED, infrastructure vieillissante, absence de PRA testé) sous contrainte forte : échéance dure au 1er janvier 2027, budget de 200 000 € TTC, et un socle réglementaire non négociable — hébergement HDS, RGPD / art. 9 (données de santé), exigences AI Act pour tout module prédictif, et vigilance Cloud Act sur le choix des prestataires.

Ce cadre fonctionnel se décline en cinq objectifs stratégiques, qui structurent l'ensemble des choix techniques présentés dans ce document :

- **O1 — Sécurité & conformité** : mise en conformité RGPD/HDS, MFA, chiffrement, traçabilité des accès aux données de santé, remédiation des non-conformités identifiées (Annexe IT-10).

- **O2 — Coordination inter-services** : fiabilisation de la circulation d'information (admissions, allergies, prescriptions, planning) via un référentiel commun.

- **O3 — Continuité de service** : disponibilité 24/7, PRA formalisé avec RTO cible < 4h, sauvegardes 3-2-1 avec copie hors site.

- **O4 — IA en soutien au diagnostic :** intégration progressive d'un assistant d'aide au diagnostic cardiologique, fondé sur l'analyse d'électrocardiogrammes (ECG), visant à soutenir — sans s'y substituer — le jugement clinique du médecin. Non prioritaire en phase 1.

- **O5 — Unification documentaire** : remplacement des silos Access/Excel/papier par une GED centralisée et un référentiel de permissions RBAC cohérent.

Le présent cahier des charges technique traduit ces objectifs en exigences d'architecture, d'infrastructure, de sécurité et d'intégration, sur la base de l'état des lieux AS-IS détaillé dans le Dossier technique.

### 2. Validation des besoins fonctionnels en techniques (matrice de traçabilité)

Pour savoir comment réaliser le système d'information, il faut déterminer, pour chaque besoin fonctionnel, les composants techniques qui le concrétisent. Le tableau ci-dessous établit ce lien entre les besoins fonctionnels et leurs solutions techniques correspondantes (composant, API/service, données, écran), en reprenant la nomenclature des modules définie dans le Dossier d'architecture (Admission, Dossier Patient, Soins, Restauration, Logistique, RH, Parc Auto, Support IT, et les modules transversaux Identité & Accès, Audit & Conformité, Notifications).

Cette matrice nous a permis de vérifier qu'aucun besoin Must Have n'a été oublié et que chacun dispose d'une réponse technique adaptée.

#### 2.1. Matrice de traçabilité fonctionnel vers technique

|**Code**|**Fonctionnalité (CDC-F)**|**Priorité MoSCoW**|**Composant(s) technique(s)**|**API / Service**|**Entités BDD**|**Écran / Interface**|
|---|---|---|---|---|---|---|
|F1.1|Authentification via identité fédérée|Must|Module Identité & Accès, annuaire d'identité consolidé, protocole d'authentification fédérée|POST /auth/login, GET /auth/userinfo, POST /auth/logout|UTILISATEUR, SESSION|Page de connexion SSO|
|F1.2|MFA sur comptes à privilèges et accès distants|Must|Module Identité & Accès, serveur de second facteur, politique d'authentification conditionnelle|POST /auth/mfa/verify, POST /auth/mfa/enroll|MFA_TOKEN, UTILISATEUR|Page de vérification MFA, interface d'enrôlement|
|F1.3|Traçabilité et chiffrement des accès patients|Must|Module Audit & Conformité, bus d'événements (in-process, pattern outbox), chiffrement applicatif|Asynchrone (publication d'événements d'audit) ; GET /audit/logs (DSI/DPO)|LOG_AUDIT_MEDICAL (append-only)|Interface de consultation des logs (DSI, DPO)|
|F2.1|Enregistrement d'admission numérique|Must|Module Admission|POST /admissions, GET /admissions/{id}, PATCH /admissions/{id}/statut|PATIENT, DOSSIER_MEDICAL|Formulaire d'admission (Accueil)|
|F2.2|Affectation de chambre en temps réel|Must|Module Admission (référentiel chambre) + Module Logistique (état temps réel), bus d'événements|GET /chambres/disponibles, PATCH /chambres/{id}/statut|CHAMBRE|Interface gestion des chambres (Accueil, Entretien)|
|F2.3|File d'attente numérique horodatée|Must|Module Admission, canal temps réel|POST /files-attente/tickets, GET /files-attente/statut|TICKET_FILE_ATTENTE|Borne de ticket, écran d'affichage, tableau de bord temps d'attente|
|F3.1|Propagation des allergies (< 5 min)|Must|Module Dossier Patient (émetteur), bus d'événements, Module Restauration (consommateur)|POST /patients/{id}/allergies, GET /patients/{id}/allergies|ALLERGIE, REGIME_ALIMENTAIRE|Fiche patient, tableau de bord régimes du jour|
|F3.2|Routage nominatif des prescriptions|Must|Module Dossier Patient, bus d'événements (notification ciblée vers Module Soins)|POST /prescriptions, PATCH /prescriptions/{id}/accuse-reception|PRESCRIPTION|Saisie de prescription (Médecin), liste des soins (Infirmier)|
|F3.3|Partage du dossier patient selon habilitation|Must|Module Dossier Patient, contrôle d'accès par rôle (Module Identité & Accès), cache applicatif|GET /patients/{id}/dossier, POST /patients/{id}/observations|DOSSIER_MEDICAL, OBSERVATION|Dossier patient unifié (accès différencié par rôle)|
|F4.1|Dépôt documentaire centralisé (GED)|Must|Service de gestion documentaire (schéma dédié), stockage objet chiffré (hébergement certifié HDS)|POST /ged/documents, GET /ged/documents/{id} /versions|DOCUMENT (index)|Interface de dépôt documentaire|
|F4.2|Recherche et consultation documentaire|Must|Service de gestion documentaire, moteur de recherche indexé|GET /ged/documents?filtre=..., GET /ged/documents/{id}|DOCUMENT (index)|Interface de recherche documentaire|
|F4.3|Dématérialisation des échanges inter-services|Must|Service de gestion documentaire, Module Notifications|POST /ged/documents/partage|DOCUMENT, PARTAGE_DOCUMENT|Notification dans l'interface métier destinataire|
|F5.1|Suivi des stocks avec alertes|Must|Module Restauration (stock alimentaire) + Module Logistique (stock entretien), Module Notifications|GET /stocks, PATCH /stocks/{id}/quantite, GET /stocks/alertes|STOCK|Interface de gestion des stocks et alertes|
|F5.2|Planification des repas|Should|Module Restauration|POST /repas/planification, GET /repas/previsions-jour|REPAS_JOURNALIER|Interface planification cuisine|
|F5.2bis|Réservation de véhicule|Should|Module Parc Auto|POST /vehicules/reservations|RESERVATION_VEHICULE, VEHICULE|Interface réservation véhicules|
|F5.3|Assistant IA d'aide au diagnostic cardiologique (ECG)|Could|Module d'analyse par apprentissage automatique, déployé isolément, supervision humaine obligatoire|GET /ia/ecg/{id}/analyse, POST /ia/ecg/{id}/validatio n-medecin|Tracés ECG historisés, résultats d'analyse horodatés|Écran d'aide au diagnostic (Médecin/Cardiologue uniquement, non autonome)|
|F6.1|Prévention de la fuite de données|Must|Dispositif de prévention de perte de données, politique de gestion des terminaux|Infrastructure uniquement ; alertes publiées vers Module Audit & Conformité|LOG_DLP|Aucun écran utilisateur ; rapports DSI|
|F6.2|Hébergement certifié + PRA (RTO < 4h)|Must|Héberge ment certifié HDS, site de secours, réplication asynchrone|POST /pra/test-bascule|Bases répliquées sur site secondaire|Tableau de bord PRA (DSI, Direction)|
|F6.3|Supervision temps réel + KPI disponibilité|Should|Plateforme de supervision (métriques + visualisation), Module Audit & Conformité|GET /metrics (interne)|Métriques (base temporelle), logs|Tableau de bord disponibilité et sécurité (DSI)|
|F7.1|Gestion des comptes/rôles /habilitations|Must|Module Identité & Accès, interface d'administration|PATCH /admin/utilisateurs/{id}/roles, POST /admin/utilisateurs|UTILISATEUR, ROLE, HABILITATION|Interface d'administration des comptes (DSI)|
|F7.2|Paramétrage des référentiels métier|Should|Interface d'administration par service|PUT /admin/referentiels/{ service}/{entite}|REFERENTIEL (par service)|Interface backoffice de paramétrage|
|F7.3|Tableau de bord conformité et usage|Should|Module Audit & Conformité, plateforme de supervision|GET /conformite/kpi, GET /conformite/audit-trail|Logs d'audit, métriques|Tableau de bord conformité (Direction, DSI, DPO)|
|F7.4|Gestion des tickets informatiques|Should|Module Support IT, Module Notifications|POST /tickets, PATCH /tickets/{id}/statut|TICKET_INFORMATIQUE|Portail de ticket, interface de gestion (GG_IT)|
|F8.1|Dossiers du personnel dématérialisés|Should|Module RH, service de gestion documentaire|GET /rh/employes/{id}, POST /rh/employes|EMPLOYE, CONTRAT|Interface de gestion des dossiers salariés|
|F8.2|Plannings et absences du personnel|Should|Module RH|GET /rh/plannings, POST /rh/plannings|PLANNING|Interface de planification|
|F8.3|Droits RGPD des salariés|Should|Module RH, registre des traitements|GET /rh/employes/{id}/donnees-personnelles, DELETE /.../donnees-personnelles|EMPLOYE (champs chiffrés), journal des demandes|Accès salarié à son dossier, interface DPO|

##### Changements apportés :

- **F5.3** entièrement requalifiée : assistant ECG au lieu de la prévision logistique.

- **F5.2** scindée en deux lignes (repas / véhicules) plutôt qu'une seule ligne mêlant trois modules — évite la dilution de responsabilité relevée précédemment.

- **F3.1** : consommateur corrigé de "Logistique" vers "Restauration", cohérent avec le Dossier d'architecture (c'est la Restauration qui consulte les allergies, pas la Logistique).

- ● **F2.2** : désormais rattachée explicitement aux deux modules réellement concernés (Admission pour le référentiel, Logistique pour l'état temps réel), au lieu de "Logistique" seul.

- Toutes les colonnes "Composant(s) technique(s)" nomment désormais le module architectural exact plutôt qu'un vague "service métier".

### 3. Spécifications fonctionnelles techniques détaillées

##### F1.1 — Authentification via identité fédérée (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Tout utilisateur du SI (soins, administratif, direction)|
|Préconditions|Compte nominatif existant dans l'annuaire d'identité consolidé ; suppression préalable des comptes génériques|
|Scénario nominal|Utilisateur → saisie identifiant/mot de passe →POST /auth/login→ validation contre l'annuaire → émission d'un jeton de session|
|Scénario alternatif|Connexion depuis un poste macOS (médecin) intégré au domaine après la phase de coexistence|
|Scénario d'erreur|Identifiants invalides → rejet avec compteur de tentatives ; verrouillage du compte après seuil défini|
|Règles de gestion|Aucun compte générique ou partagé autorisé ; un compte = une personne physique identifiée|
|Priorité|Must Have|

##### F1.2 — MFA sur comptes à privilèges et accès distants (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|DSI (comptes à privilèges), tout utilisateur en accès distant|
|Préconditions|Compte enrôlé au second facteur ; authentification primaire déjà validée|
|Scénario nominal|POST /auth/login réussi →POST /auth/mfa/verify→ accès accordé|
|Scénario alternatif|Premier enrôlement →POST /auth/mfa/enroll avant première connexion à privilèges|
|Scénario d'erreur|Second facteur invalide ou expiré → accès refusé, tentative journalisée|
|Règles de|MFA obligatoire pour tout accès administrateur, VPN, et messagerie|
|gestion|externe ; aucune exception|
|Priorité|Must Have|

##### F1.3 — Traçabilité et chiffrement des accès aux données patients (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Tout utilisateur consultant/modifiant un dossier patient ; DSI/DPO (consultation des journaux)|
|Préconditions|Action déclenchée sur une donnée de santé (lecture, création, modification, suppression)|
|Scénario nominal|Action utilisateur sur le dossier patient → événement d'audit publié automatiquement → stockage immuable dans le référentiel de journalisation|
|Scénario alternatif|Consultation des journaux par le DPO à des fins de contrôle →GET /audit/logs(accès restreint)|
|Scénario d'erreur|Échec de publication de l'événement d'audit → l'action métier elle-même est bloquée (l'audit n'est pas optionnel)|
|Règles de gestion|Toute donnée de santé est chiffrée au repos ; aucune action sur un dossier patient sans trace correspondante ; rétention conforme aux durées RGPD|
|Priorité|Must Have|

**F2.1 — Enregistrement d'admission numérique (Must)**

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Accueil|
|Préconditions|Identité du patient vérifiable (nouvelle admission ou dossier existant)|
|Scénario nominal|POST /admissions→ création du dossier ou rattachement à un dossier existant → statut initial « en cours »|
|Scénario alternatif|Mise à jour du statut d'une admission existante →PATCH /admissions/{id}/statut|
|Scénario|Doublon patient détecté → alerte de rapprochement avant validation|
|d'erreur||
|Règles de gestion|Une admission ne peut être finalisée sans allergies renseignées (lien avec F3.1)|
|Priorité|Must Have|

##### F2.2 — Affectation de chambre en temps réel (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Accueil, Entretien|
|Préconditions|Chambre existante avec statut à jour|
|Scénario nominal|GET /chambres/disponibles→PATCH /chambres/{id}/statut avec verrou optimiste → événement de changement de statut diffusé à Accueil et Entretien|
|Scénario alternatif|Entretien signale une chambre « à nettoyer » après sortie patient|
|Scénario d'erreur|Conflit de version (chambre déjà affectée) → rejet avec code d'erreur et rafraîchissement de l'état côté client (RM2)|
|Règles de gestion|Affectation d'une chambre au statut « occupée » techniquement bloquée (RM2)|
|Priorité|Must Have|

**F2.3 — File d'attente numérique horodatée (Must)**

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Accueil, Patients (physiquement, via borne)|
|Préconditions|Borne ou poste d'accueil disponible|
|Scénario|Prise de ticket →POST /files-attente/tickets→ horodatage →|
|nominal|appel du ticket suivant → mesure du temps d'attente|
|Scénario alternatif|Priorité manuelle (urgence) accordée par l'agent d'accueil|
|Scénario d'erreur|Perte de connexion à la borne → dégradation en gestion manuelle temporaire|
|Règles de gestion|Chaque étape horodatée pour permettre le calcul du KPI temps d'attente (objectif O3)|
|Priorité|Must Have|

##### F3.1 — Transmission automatique des allergies (Must) — fonctionnalité phare

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Accueil / Médecin (déclencheurs de la saisie), Cuisine (destinataire, mise à jour du régime), Infirmier (consultation)|
|Préconditions|Patient enregistré en base avec dossier médical actif ; service Logistique/Restauration abonné au topic d'allergies|
|Scénario nominal|Médecin ou Accueil →POST /patients/{id}/allergies→ événement `AllergieUpdated` publié sur le bus d'événements → service Logistique consomme l'événement → mise à jour du régime alimentaire du patient (REGIME_ALIMENTAIRE) sous 2 secondes (SLO)|
|Scénario alternatif|Allergie modifiée ou levée après admission →PATCH /patients/{id}/allergies/{allergie_id}→ nouvel événement publié → propagation identique|
|Scénario d'erreur|Bus d'événements indisponible → mise en file locale côté service Médical + retry avec backoff exponentiel ; au-delà d'un seuil, alerte envoyée à la supervision (DSI) et bascule en saisie manuelle contrôlée (procédure dégradée)|
|Règles de gestion|Toute allergie saisie doit être propagée en moins de 5 minutes (RM1) ; aucun repas ne peut être validé côté cuisine tant que le contrôle allergies n'a pas été effectué ; une allergie critique bloque automatiquement la validation d'un plat incompatible|
|Priorité|Must Have|

##### F3.2 — Routage nominatif des prescriptions (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Médecin (émetteur), Infirmier responsable du patient (destinataire)|
|Préconditions|Infirmier responsable identifié dans le planning de soins|
|Scénario nominal|POST /prescriptions→ routage automatique vers l'infirmier assigné → notification →PATCH /prescriptions/{id}/accuse-reception|
|Scénario alternatif|Changement d'infirmier responsable en cours de service → re-routage automatique|
|Scénario d'erreur|Aucun infirmier assigné trouvé → alerte à l'encadrement, aucune prescription orpheline tolérée|
|Règles de gestion|Aucune prescription vers un destinataire générique (RM3) ; accusé de réception obligatoire et tracé|
|Priorité|Must Have|

##### F3.3 — Partage du dossier patient selon habilitation (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Médecin (lecture/écriture complète), Infirmier (soins/observations), Accueil (admission/allergies)|
|Préconditions|Utilisateur authentifié et rattaché à un groupe d'habilitation|
|Scénario nominal|GET /patients/{id}/dossier→ filtrage du contenu retourné selon le rôle de l'utilisateur|
|Scénario alternatif|Ajout d'une observation par un infirmier →POST /patients/{id}/observations|
|Scénario d'erreur|Utilisateur sans habilitation suffisante → accès refusé, tentative journalisée (lien F1.3)|
|Règles de gestion|Principe du moindre privilège : chaque rôle ne voit que les champs nécessaires à sa fonction|
|Priorité|Must Have|

##### F4.1 — Dépôt documentaire centralisé / GED (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Tout service selon droits (RH, Médical, Direction…)|
|Préconditions|Document numérisé ou natif disponible|
|Scénario nominal|POST /ged/documents→ stockage chiffré → versionnement automatique|
|Scénario alternatif|Dépôt d'une nouvelle version d'un document existant|
|Scénario d'erreur|Format ou taille non conforme → rejet avec message explicite|
|Règles de gestion|Aucun document sensible ne doit transiter ou être stocké hors de la GED (fin des partages réseau)|
|Priorité|Must Have|

##### F4.2 — Recherche et consultation documentaire (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Tout utilisateur habilité|
|Préconditions|Document indexé lors de son dépôt|
|Scénario nominal|GET /ged/documents?filtre=...→ résultats limités aux documents autorisés pour le rôle|
|Scénario alternatif|Recherche par date, service ou type de document|
|Scénario d'erreur|Aucun résultat ou accès non autorisé → liste vide, sans divulguer l'existence du document|
|Règles de gestion|Le filtrage par habilitation s'applique aussi aux résultats de recherche (pas seulement à l'accès direct)|
|Priorité|Must Have|

##### F4.3 — Dématérialisation des échanges inter-services (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Service émetteur, service destinataire|
|Préconditions|Document déjà déposé dans la GED|
|Scénario nominal|POST /ged/documents/partage→ notification au service destinataire|
|Scénario alternatif|Partage à plusieurs services simultanément|
|Scénario d'erreur|Service destinataire inexistant ou désactivé → erreur explicite à l'émetteur|
|Règles de gestion|Le mail et les partages réseau ne sont plus le vecteur principal d'échange documentaire inter-services|
|Priorité|Must Have|

##### F5.1 — Suivi des stocks avec alertes (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Cuisine, DSI (alertes techniques)|
|Préconditions|Article référencé avec seuil d'alerte défini|
|Scénario nominal|Mise à jour de quantité →PATCH /stocks/{id}/quantite→ déclenchement d'alerte si seuil franchi|
|Scénario alternatif|Alerte de péremption anticipée (date limite approchante)|
|Scénario d'erreur|Quantité négative ou incohérente → rejet de la saisie|
|Règles de gestion|Alerte automatique sur rupture et péremption, sans intervention manuelle de vérification|
|Priorité|Must Have|

##### F5.2 — Planification repas / parc automobile (Should)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Cuisine (planification repas), Parc Auto / tout utilisateur (réservation véhicule), RH (plannings personnel associés)|
|Préconditions|Admissions actives et régimes alimentaires à jour (lien F3.1) ; véhicule référencé et disponible|
|Scénario nominal|Cuisine génère une prévision de repas à partir du nombre d'admissions actives et des régimes en cours →POST /repas/planification; en parallèle, un utilisateur réserve un véhicule pour un déplacement →POST /vehicules/reservations|
|Scénario alternatif|Consultation des prévisions du jour sans modification →GET /repas/previsions-jour|
|Scénario d'erreur|Réservation d'un véhicule déjà occupé sur le créneau demandé → rejet avec proposition de créneau ou véhicule alternatif|
|Règles de gestion|La prévision de repas s'appuie exclusivement sur les données réelles d'admission et de régime (pas d'estimation manuelle) ; une réservation de véhicule ne peut chevaucher une réservation existante|
|Priorité|Should Have|

_(Note : F5.3 — Prévision IA logistique — n'est pas détaillée à ce stade : sa mise en œuvre est conditionnée à la stabilisation du socle sécurité et à la qualification réglementaire applicable, cf. préambule O4.)_

**F6.1 — Prévention de la fuite de données / DLP (Must)**

|**Champ**|**Valeur**|
|---|---|
|Acteurs|DSI (configuration), tout utilisateur (application transparente)|
|Préconditions|Politique de gestion des postes et terminaux déployée|
|Scénario nominal|Tentative de copie vers un support USB non autorisé → blocage automatique → alerte journalisée|
|Scénario alternatif|Équipement biomédical nécessitant une exception → liste blanche documentée|
|Scénario|Tentative de contournement détectée → alerte prioritaire à la supervision|
|d'erreur||
|Règles de gestion|Blocage par défaut ; exception uniquement sur justification documentée et validée par la DSI|
|Priorité|Must Have|

##### F6.2 — Hébergement certifié + PRA, RTO < 4h (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|DSI, Direction Générale (validation des tests)|
|Préconditions|Réplication vers site secondaire opérationnelle|
|Scénario nominal|Sinistre sur le site principal → bascule vers le site de secours → reprise de service en moins de 4 heures|
|Scénario alternatif|Test de bascule planifié (hors incident réel) →POST /pra/test-bascule|
|Scénario d'erreur|Échec de bascule → escalade immédiate, procédure manuelle de continuité activée|
|Règles de gestion|Test de PRA obligatoire à fréquence régulière, avec rapport transmis à la Direction|
|Priorité|Must Have|

**F6.3 — Supervision temps réel + KPI disponibilité (Should)**

|**Champ**|**Valeur**|
|---|---|
|Acteurs|DSI|
|Scénario|Collecte continue des métriques de disponibilité → alerte automatique en|
|nominal|cas de dépassement de seuil (SLO 99,9 %)|
|Scénario|Perte de collecte elle-même → alerte de second niveau (« qui surveille le|
|d'erreur|surveillant »)|
|Règles de gestion|Tout dépassement de seuil de disponibilité génère une alerte sans délai|
|Priorité|Should Have|

##### F7.1 — Gestion des comptes, rôles et habilitations (Must)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|DSI|
|Préconditions|Utilisateur identifié comme entrant, sortant, ou en changement de fonction|
|Scénario nominal|Création de compte nominatif → affectation à un groupe d'habilitation correspondant au rôle métier|
|Scénario alternatif|Révocation immédiate des droits lors d'un départ|
|Scénario d'erreur|Tentative de création de compte générique ou partagé → bloquée par construction|
|Règles de gestion|Aucun compte générique toléré ; un rôle = un ensemble d'habilitations documenté|
|Priorité|Must Have|

##### F7.2 — Paramétrage des référentiels métier (Should)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Responsables de service (paramétrage métier), DSI (configuration technique)|
|Préconditions|Référentiel existant pour le service concerné (ex. types de régimes, catégories de tickets, types de chambres)|
|Scénario nominal|Responsable de service accède à l'interface backoffice →PUT /admin/referentiels/{service}/{entite}→ mise à jour du référentiel appliquée immédiatement aux modules concernés|
|Scénario alternatif|Ajout d'une nouvelle valeur de référentiel (ex. nouveau type de chambre) plutôt que modification d'une existante|
|Scénario d'erreur|Suppression d'une valeur de référentiel encore utilisée par des données actives → rejet avec liste des dépendances|
|Règles de gestion|Chaque service ne peut modifier que ses propres référentiels ; toute modification est historisée|
|Priorité|Should Have|

##### F7.3 — Tableau de bord conformité et usage (Should)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Direction Générale, DSI, DPO|
|Préconditions|Journaux d'audit et métriques de disponibilité alimentés en continu (liens F1.3, F6.3)|
|Scénario nominal|Consultation périodique →GET /conformite/kpi→ agrégation des indicateurs (accès aux données de santé, disponibilité, incidents)|
|Scénario alternatif|Export du tableau de bord pour le reporting mensuel COPIL ou semestriel ARS →GET /conformite/audit-trail|
|Scénario d'erreur|Source de données indisponible (journaux ou métriques) → indicateur affiché comme incomplet plutôt que masqué silencieusement|
|Règles de gestion|Les indicateurs de conformité doivent rester consultables même en cas de panne partielle d'un module source|
|Priorité|Should Have|

##### F7.4 — Gestion des tickets informatiques (Should)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Tout utilisateur (déclarant), DSI (traitant)|
|Scénario nominal|POST /tickets→ affectation → suivi de statut jusqu'à résolution|
|Scénario|Ticket sans réponse au-delà d'un délai → relance automatique|
|d'erreur||
|Règles de gestion|Remplace le support par email/téléphone actuel ; chaque incident doit être traçable|
|Priorité|Should Have|

##### F8.1 — Dossiers du personnel dématérialisés (Should)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|RH|
|Scénario nominal|Dossier salarié créé ou mis à jour, pièces justificatives déposées via la GED|
|Scénario d'erreur|Document RH déposé sans habilitation RH → rejet|
|Règles de gestion|Fin du stockage papier/disque local pour les données RH (conformité RGPD)|
|Priorité|Should Have|

##### F8.2 — Plannings et absences du personnel (Should)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|RH (gestion), responsables de service (consultation)|
|Préconditions|Dossier salarié existant dans le référentiel RH|
|Scénario nominal|RH crée ou modifie un planning →POST /rh/plannings→ visible par le responsable de service concerné|
|Scénario alternatif|Salarié déclare une absence (congé, arrêt) → mise à jour du planning correspondant|
|Scénario d'erreur|Chevauchement de planning ou effectif minimum non respecté sur un service → alerte avant validation|
|Règles de gestion|Le planning ne peut être modifié que par RH ; les responsables de service ont un accès en lecture seule|

Priorité Should Have

##### F8.3 — Droits RGPD des salariés (Should)

|**Champ**|**Valeur**|
|---|---|
|Acteurs|Salarié (demandeur), DPO (traitant)|
|Préconditions|Salarié authentifié, demande d'exercice de droit formulée|
|Scénario nominal|Salarié consulte ses propres données personnelles →GET /rh/employes/{id}/donnees-personnelles|
|Scénario alternatif|Demande d'effacement →DELETE /rh/employes/{id}/donnees-personnelles→ traitement par le DPO selon le registre des traitements|
|Scénario d'erreur|Demande d'effacement sur des données à conservation légale obligatoire (ex. paie) → rejet motivé, information au salarié|
|Règles de gestion|Toute demande d'exercice de droit est journalisée et traitée dans le délai légal RGPD|
|Priorité|Should Have|

### 4. Modélisation des processus métiers — UML

#### 1. Diagramme de cas d’utilisation

Avant de détailler le fonctionnement interne du système, il faut d'abord fixer sa frontière : qui interagit avec lui, et pour faire quoi. C'est l'objet du diagramme de cas d'utilisation. Il reprend les acteurs identifiés dans la matrice de traçabilité (Accueil, Médecin, Infirmier, Cuisine, DSI, DPO) et les associe aux fonctionnalités _Must Have_ et _Should Have_ qui les concernent directement — sans entrer dans le détail des échanges techniques, qui sera traité dans le diagramme de séquence suivant.

Cette vue sert de vérification croisée avec le CDC fonctionnel : si un acteur métier ne se retrouve rattaché à aucun cas d'utilisation, ou inversement si un cas d'utilisation n'a pas d'acteur clairement identifié, c'est le signe d'un besoin mal cadré — un contrôle utile avant de passer à la conception détaillée.

_<u>Remarque: L'ensemble des diagrammes présentés dans ce document a été construit à partir</u> d'une description textuelle (syntaxe PlantUML), puis visualisé via un outil dédié, plutôt que dessiné manuellement. Cette approche permet de faire évoluer chaque diagramme aussi facilement qu'on modifierait une ligne de code, sans avoir à repositionner des blocs à la main à chaque ajout ou correction — une pratique aujourd'hui largement adoptée en ingénierie logicielle (« diagram as code »), qui facilite le maintien de la documentation à jour tout au long du projet._

```plantuml
@startuml MontVert_UseCase
left to right direction
actor "Agent Accueil" as Accueil
actor "Médecin" as Medecin
actor "Infirmier" as Infirmier
actor "Agent Cuisine" as Cuisine
actor "DSI / Administrateur" as DSI
actor "DPO" as DPO
rectangle "Système d'information Mont Vert" {
usecase "S'authentifier / MFA" as UC1
usecase "Enregistrer une admission" as UC2
usecase "Affecter une chambre" as UC3
usecase "Gérer la file d'attente" as UC4
usecase "Saisir / consulter une allergie" as UC5
usecase "Router une prescription" as UC6
usecase "Consulter le dossier patient" as UC7
usecase "Déposer / rechercher un document" as UC8
usecase "Suivre les stocks et alertes" as UC9
usecase "Administrer comptes et habilitations" as UC10
usecase "Consulter les journaux d'audit" as UC11
usecase "Superviser disponibilité et conformité" as UC12
}
Accueil --> UC1
Accueil --> UC2
Accueil --> UC3
Accueil --> UC4
Accueil --> UC5
Accueil --> UC7
Accueil --> UC8
Medecin --> UC1
Medecin --> UC5
Medecin --> UC6
Medecin --> UC7
Medecin --> UC8
Infirmier --> UC1
Infirmier --> UC6
Infirmier --> UC7
Cuisine --> UC1
Cuisine --> UC5
Cuisine --> UC9
DSI --> UC1
DSI --> UC10
DSI --> UC12
DSI --> UC8
DPO --> UC11
DPO --> UC12
@enduml
```

![](images/dossier.pdf-0061-00.png)

#### 2. Diagramme de séquence – création du dossier patient à l'admission

Le diagramme de cas d'utilisation a montré que la quasi-totalité des services de la clinique — accueil, médecin, infirmier, cuisine — interagit d'une manière ou d'une autre avec le dossier patient. Ce n'est pas un hasard : le dossier patient est l'objet central autour duquel s'organise toute l'activité clinique. Une allergie n'existe que rattachée à un dossier, une prescription ne peut être émise sans dossier, un lit ne peut être affecté sans admission liée à un dossier. Sans dossier, aucun service ne peut fonctionner.

Et ce dossier commence toujours par le même point d'entrée : l'admission à l'accueil. C'est cette étape fondatrice que détaille ce diagramme — l'enregistrement d'un patient et la création de son dossier médical (F2.1), premier maillon d'une chaîne dont tout le reste du système dépend.

```plantuml
@startuml MontVert_Sequence_CreationDossier
actor Accueil
participant "Passerelle API" as Gateway
participant "Service Médical/Soins" as Medical
database "Base de données" as BDD
Accueil -> Gateway : POST /admissions
Gateway -> Medical : Transmettre la demande d'admission
Medical -> BDD : Rechercher patient existant
alt Patient déjà connu
BDD --> Medical : Dossier existant trouvé
Medical -> BDD : Rattacher nouvelle admission au dossier
else Nouveau patient
BDD --> Medical : Aucun dossier trouvé
Medical -> BDD : Créer PATIENT
Medical -> BDD : Créer DOSSIER_MEDICAL associé
Medical -> BDD : Créer ADMISSION (statut : en cours)
end
BDD --> Medical : Confirmation d'enregistrement
Medical --> Gateway : 201 Created
Gateway --> Accueil : Confirmation admission
alt Doublon patient détecté
BDD --> Medical : Correspondance partielle trouvée
Medical --> Gateway : Alerte de rapprochement
Gateway --> Accueil : Demande de vérification avant validation
end
@enduml
```

![](images/dossier.pdf-0063-02.png)

#### 3. Diagramme de classes

Avec neuf services, un socle réglementaire strict (RGPD art. 9, HDS) et des flux transverses critiques (allergie, prescription, chambre), le système de Mont Vert ne peut pas se concevoir « au fil de l'eau » : avant d'écrire la moindre ligne de code, il faut savoir précisément quelles données existent, à qui elles appartiennent, et comment elles s'articulent entre elles. Le diagramme de classes répond à ce besoin : il fixe la structure du domaine — chaque entité (patient, admission, allergie, dossier, chambre…), ses attributs et ses relations avec les autres — avant toute décision d'implémentation.

Cette étape sert de garde-fou contre deux risques symétriques identifiés dès la matrice de traçabilité : oublier une donnée nécessaire à un besoin _Must Have_ , ou au contraire complexifier le modèle avec des entités qui ne répondent à aucun besoin réel. Chaque classe du diagramme

reprend directement les entités identifiées dans la colonne « Entités BDD » de la matrice, garantissant que la structure de données reste ancrée dans les besoins métier plutôt que construite a priori.

```plantuml
@startuml
skinparam nodesep 60
skinparam ranksep 80
package "Identité & Sécurité" {
class UTILISATEUR {
+id : UUID
+nom : String
+identifiantFedere : String
+statut : Enum
}
class ROLE {
+id : UUID
+libelle : String
}
class HABILITATION {
+id : UUID
+ressource : String
+niveauAcces : Enum
}
class SESSION {
+id : UUID
+dateDebut : DateTime
+dateExpiration : DateTime
}
class MFA_TOKEN {
+id : UUID
+type : Enum
+dateEnrolement : DateTime
}
class LOG_AUDIT_MEDICAL {
+id : UUID
+action : Enum
+horodatage : DateTime
+utilisateurId : UUID
}
class LOG_DLP {
+id : UUID
+evenement : String
+horodatage : DateTime
}
}
package "Médical & Soins" {
class PATIENT {
+id : UUID
+nom : String
+prenom : String
+dateNaissance : Date
}
class DOSSIER_MEDICAL {
+id : UUID
+dateCreation : DateTime
}
class ADMISSION {
+id : UUID
+statut : Enum
+dateEntree : DateTime
}
class ALLERGIE {
+id : UUID
+libelle : String
+criticite : Enum
}
note left of ALLERGIE
Accès en lecture :
Médecin, Infirmier (via dossier complet)
Cuisine (accès direct, sans le reste du dossier)
end note
class PRESCRIPTION {
+id : UUID
+dateEmission : DateTime
+accuseReception : Boolean
}
class OBSERVATION {
+id : UUID
+contenu : Text
+horodatage : DateTime
}
class TICKET_FILE_ATTENTE {
+id : UUID
+horodatage : DateTime
+statut : Enum
}
}
package "Logistique & Restauration" {
class CHAMBRE {
+id : UUID
+statut : Enum
+version : Integer
}
class REGIME_ALIMENTAIRE {
+id : UUID
+restrictions : String
}
class STOCK {
+id : UUID
+quantite : Integer
+seuilAlerte : Integer
}
class REPAS_JOURNALIER {
+id : UUID
+date : Date
+quantitePrevue : Integer
}
class VEHICULE {
+id : UUID
+immatriculation : String
}
class RESERVATION_VEHICULE {
+id : UUID
+dateDebut : DateTime
+dateFin : DateTime
}
}
package "Documentaire" {
class DOCUMENT {
+id : UUID
+type : Enum
+version : Integer
}
class PARTAGE_DOCUMENT {
+id : UUID
+serviceDestinataire : String
+datePartage : DateTime
}
}
package "Administratif & RH" {
class EMPLOYE {
+id : UUID
+nom : String
}
class CONTRAT {
+id : UUID
+typeContrat : Enum
}
class PLANNING {
+id : UUID
+periode : DateRange
}
class TICKET_INFORMATIQUE {
+id : UUID
+statut : Enum
}
class REFERENTIEL {
+id : UUID
+service : String
+cle : String
+valeur : String
}
}
' Relations Identité
UTILISATEUR "1" -- "1" ROLE : possède
ROLE "1" -- "*" HABILITATION : regroupe
UTILISATEUR "1" -- "*" SESSION : ouvre
UTILISATEUR "1" -- "0..1" MFA_TOKEN : enrôle
UTILISATEUR "1" -- "*" LOG_AUDIT_MEDICAL : génère
UTILISATEUR "1" -- "*" LOG_DLP : déclenche
' Relations Médical — PATIENT = identité, DOSSIER_MEDICAL = contenu clinique
PATIENT "1" -- "1" DOSSIER_MEDICAL : possède
PATIENT "1" -- "*" ADMISSION : effectue
PATIENT "1" -- "*" TICKET_FILE_ATTENTE : prend
DOSSIER_MEDICAL "1" -- "*" ALLERGIE : contient
DOSSIER_MEDICAL "1" -- "*" PRESCRIPTION : contient
DOSSIER_MEDICAL "1" -- "*" OBSERVATION : contient
DOSSIER_MEDICAL "1" -- "1" REGIME_ALIMENTAIRE : détermine
ADMISSION "*" -- "0..1" CHAMBRE : occupe (si hospitalisation)
PRESCRIPTION "*" -- "1" UTILISATEUR : émise par (Médecin)
PRESCRIPTION "*" -- "1" UTILISATEUR : routée vers (Infirmier)
' Relations Logistique — Cuisine accède directement au régime, dérivé des allergies
ALLERGIE "*" -- "1" REGIME_ALIMENTAIRE : détermine
REGIME_ALIMENTAIRE "1" -- "*" REPAS_JOURNALIER : détermine
VEHICULE "1" -- "*" RESERVATION_VEHICULE : fait l'objet de
UTILISATEUR "1" -- "*" STOCK : met à jour
' Relations Documentaire
UTILISATEUR "1" -- "*" DOCUMENT : dépose
DOCUMENT "1" -- "*" PARTAGE_DOCUMENT : est partagé via
DOCUMENT "*" -- "0..1" EMPLOYE : rattaché à (RH)
DOCUMENT "*" -- "0..1" DOSSIER_MEDICAL : rattaché à (Médical)
' Relations RH
EMPLOYE "1" -- "*" CONTRAT : signe
EMPLOYE "1" -- "*" PLANNING : est affecté à
UTILISATEUR "1" -- "*" TICKET_INFORMATIQUE : déclare
UTILISATEUR "1" -- "*" REFERENTIEL : configure
@enduml
```

![](images/dossier.pdf-0069-01.png)

#### 4. Diagramme d'activité — parcours patient (admission → sortie)

Les diagrammes précédents ont montré la structure des interactions (cas d'utilisation), l'étape fondatrice du dossier patient (séquence), puis les entités qui composent ce dossier et leurs relations (classes). Il reste à représenter le fil conducteur complet : comment ce dossier, une fois créé ou retrouvé, accompagne le patient à chaque étape de son passage dans la clinique — jusqu'à sa sortie, ou jusqu'à son départ en ambulatoire.

Ce parcours n'est pas linéaire : il reflète des décisions réelles prises par le médecin, pas un simple enchaînement mécanique de fonctionnalités. Un patient déjà connu ne crée pas un nouveau dossier à chaque visite — son admission vient s'ajouter à son historique existant. Une consultation n'est pas toujours une première visite : pour un patient déjà suivi, il s'agit souvent de constater une évolution et d'ajuster un traitement plutôt que de poser un nouveau diagnostic. Et surtout, c'est le médecin — pas l'accueil — qui décide si une hospitalisation est nécessaire : environ 20 % des patients repartent en ambulatoire sans jamais toucher à une chambre. Ce n'est que dans le cas contraire que la chaîne chambre → cuisine se déclenche, puisque transmettre une allergie à la cuisine pour un patient qui ne reste pas n'aurait pas de sens.

Ce diagramme regroupe ainsi l'ensemble de ces branchements pour donner une vue d'ensemble fidèle à la réalité du terrain, plutôt qu'un parcours idéalisé.

```plantuml
@startuml MontVert_Activite_ParcoursPatient
start
:Arrivée du patient;
:Prise de ticket file d'attente (F2.3);
:Recherche du patient dans le système;
if (Patient déjà connu ?) then (oui)
:Rattacher une nouvelle admission au dossier existant;
else (non)
:Créer le patient et son dossier médical;
:Créer une admission (F2.1);
endif
if (Type de visite ?) then (première consultation)
:Consultation médicale;
:Médecin établit un diagnostic;
else (suivi / contrôle)
:Consultation de suivi;
:Médecin consulte l'historique du dossier (F3.3);
:Médecin constate l'évolution et ajuste le traitement;
:Ajout d'une observation au dossier (F3.3);
endif
if (Hospitalisation nécessaire ?) then (non - ambulatoire)
:Prescription de traitement ambulatoire (F3.2);
:Routage vers pharmacie / suivi externe;
:Clôture de l'admission dans le dossier patient;
stop
else (oui)
endif
if (Allergies connues ?) then (oui)
:Saisie ou mise à jour des allergies dans le dossier (F3.1);
:Propagation vers Cuisine et Infirmier;
else (non)
:Admission sans allergie déclarée;
endif
:Affectation d'une chambre (F2.2);
:Prescription de soins et traitement (F3.2);
:Routage nominatif vers l'infirmier responsable;
repeat
:Exécution des soins;
:Ajout d'une observation au dossier (F3.3);
:Préparation du repas selon le régime (F5.2);
repeat while (Sortie autorisée par le médecin ?) is (non)
->oui;
:Mise à jour du statut de la chambre (à nettoyer);
:Entretien libère la chambre (F2.2);
:Clôture de l'admission dans le dossier patient;
stop
@enduml
```

![](images/dossier.pdf-0072-00.png)

### 5. Architecture applicative & recommandation d'infrastructure

L'analyse architecturale complète du système Mont Vert a fait l'objet d'un travail dédié, formalisé dans le _Dossier d'architecture : Monolithe modulaire_ , ainsi que dans plusieurs ADR (Architecture Decision Records) documentant les arbitrages structurants — choix du langage principal (ADR-002), choix du système de gestion de base de données (ADR-003), et choix du style de communication inter-modules (ADR-004). Ce travail couvre notamment les drivers d'architecture, les exigences non fonctionnelles (SLI/SLO/SLA), l'analyse comparative des styles architecturaux, la modélisation C4, ainsi qu'une analyse critique des trade-offs et des risques.

La présente section reprend les extraits et conclusions pertinents de ces documents pour les intégrer au cahier des charges technique, sans en dupliquer l'intégralité.

#### 5.1. Pattern retenu et alternatives évaluées

|**Pattern**|**Verdict**|**Raison**|
|---|---|---|
|Microservices|❌ écarté|complexité opérationnelle disproportionnée pour une équipe IT restreinte (orchestration réseau, monitoring distribué) face à un volume modeste (50–80 sessions en pic)|
|Monolithe classique|❌ écarté|reproduirait le couplage fort et le manque de maintenabilité déjà à l'origine des dysfonctionnements actuels (allergie mal transmise, chambre mal affectée)|
|**Monolithe modulaire (DDD, bounded contexts)**|✅ retenu|concilie simplicité opérationnelle (un seul processus à déployer/monitorer) et structuration forte du domaine (frontières de modules garanties à la compilation via C#)|

Le choix repose sur trois drivers d'architecture prioritaires : disponibilité 24/7, conformité RGPD (art. 9), et contrainte budgétaire de 200 000 € en phase 1 — un budget incompatible avec l'infrastructure réseau et l'orchestration qu'exigerait une architecture distribuée.

#### 5.2. Composants

|**Composant**|**Rôle**|**Technologie**|**Justification**|
|---|---|---|---|
|Application Web|Point d'entrée unique|ASP.NET Core|stack unifié, pas de JavaScript|
||pour tous les utilisateurs|(C#)|séparé à maintenir ; interface différenciée par rôle|
|Backend modulaire|Cœur du système — modules métier et transversaux dans un seul processus|C#/.NET 8|encapsulation des modules vérifiée à la compilation (internal/public) plutôt que par convention — élimine le couplage non contrôlé entre données de sensibilité différente|
|Module Admission|Enregistrement, affectation chambre, file d'attente|C# (interne)|point d'entrée de tous les flux liés à un patient (F2.1–F2.3)|
|Module Dossier Patient|Source de vérité des données médicales (historique, allergies, prescriptions)|C# (interne)|ne connaît aucun autre module — c'est aux autres de l'interroger (F3.1–F3.3)|
|Module Soins, Restauration, Logistique, RH, Parc Auto, Support IT|Domaines métier respectifs|C# (interne)|frontières calquées sur la responsabilité fonctionnelle, pas sur l'organigramme|
|Identité & Accès (transversal)|Authentification fédérée, RBAC|C# (interne) + Active Directory|chaque appel inter-module vérifie les droits (F1.1, F1.2, F7.1)|
|Audit & Conformité (transversal)|Journalisation immuable, export/suppression RGPD|C# (interne) + schéma PostgreSQL dédié|rétention 12 mois minimum, immutabilité garantie par les permissions PostgreSQL (F1.3)|
|Notifications (transversal)|Alertes internes, envoi vers utilisateurs|C# (interne)|délègue l'envoi sans dupliquer la logique dans chaque module métier|
|Bus d'événements|Découplage des notifications multi-consommateurs|in-process (sans broker externe), pattern outbox|émetteur ignore ses consommateurs (PatientAdmis consommé indépendamment par Logistique et Restauration) ; choix pragmatique adapté à la maturité de l'équipe pour la phase 1|
|Base de données|Stockage centralisé, isolation par schéma|PostgreSQL|transactions ACID inter-modules, row-level security, zéro coût de licence (ADR-003)|
|Identity Provider (externe)|Authentification|Active Directory existant|intégration avec l'infrastructure déjà en place, sans couche supplémentaire|
|Carte Vitale (externe)|Vérification des droits patients|SESAM-Vitale|obligation réglementaire pour l'admission|
|Messagerie externe (externe)|Envoi d'alertes/notifications|SMTP/SMS|réutilisation possible de l'Exchange existant en phase 1|

##### Relations :

- Application Web → Backend modulaire : REST synchrone (HTTPS) pour les opérations nécessitant une réponse immédiate

- Modules métier → modules transversaux : appels systématiques pour authentification (Identité & Accès) et journalisation (Audit & Conformité)

- Modules métier entre eux → synchrone pour les lectures (ex. DossierPatientModule.getAllergies() ), événements in-process pour les notifications multi-consommateurs (ex. PatientAdmis )

- Backend modulaire → PostgreSQL : chaque module accède uniquement à son propre schéma, via son propre Repository (Entity Framework Core)

- Backend modulaire → systèmes externes : Identity Provider, Carte Vitale, Messagerie, Autorités réglementaires (CNIL/ARS)

Cette approche hybride (REST + événements) est un choix délibéré, documenté en ADR-004 : le style purement synchrone créerait un couplage direct entre modules, tandis qu'un style purement événementiel serait plus complexe à déboguer pour une équipe restreinte.

#### 5.3. Intégration d'outils IA

Conformément à l'objectif O4 (préambule) et à la décision explicite de ne pas prioriser l'IA en phase 1 : aucune brique IA métier n'est déployée au lancement. Le budget contraint et l'échéance de janvier 2027 imposent de stabiliser d'abord le socle transactionnel et sécuritaire.

|**Outil IA Usage Statut**|
|---|

|Assistant de développement (type Copilot)|Accélération du développement C#, suggestions de code|Outillage équipe, sans impact sur l'architecture cible|
|---|---|---|
|Scanner de dépendances/secrets (type Snyk/GitGuardian)|Détection de vulnérabilités en intégration continue|Outillage sécurité, phase 1|
|Monitoring applicatif prédictif|Anticipation de dégradation de performance (APM)|Envisagé pour respecter le SLO p95 < 2s|
|Module IA prédictif métier (occupation lits, prévisions repas)|Aide à la décision logistique|**Phase 2, conditionnel**— nécessite AIPD et qualification AI Act préalable (F5.3)|

### 6. Contenu et schémas des bases de données

Les diagrammes UML de la section précédente ont fixé la structure du domaine dans une logique orientée objet, pensée pour guider le développement du système. Cette section reprend ce même contenu — les mêmes entités, les mêmes relations — mais sous l'angle propre à la conception de bases de données : quelles tables seront réellement créées, avec quels champs, quelles clés et quelles contraintes.

#### 6.1. Modèle conceptuel des données (MCD)

Le modèle conceptuel de données répond à une question précise : quelles informations le système doit-il retenir, et comment se relient-elles entre elles. C'est cette structure, une fois validée, qui devient la référence à partir de laquelle les schémas physiques de base de données seront construits.

Comme pour les diagrammes UML précédents, ce modèle a été construit à partir d'une description textuelle, puis visualisé via l'outil Mocodo (mocodo.net), dédié à la notation Merise utilisée ici.

```mocodo
UTILISATEUR: id_utilisateur, nom, identifiant_federe, statut
ROLE: id_role, libelle
HABILITATION: id_habilitation, ressource, niveau_acces
SESSION: id_session, date_debut, date_expiration
MFA_TOKEN: id_mfa, type, date_enrolement
LOG_AUDIT_MEDICAL: id_log, action, horodatage
LOG_DLP: id_log_dlp, evenement, horodatage

POSSEDE_ROLE, 1N UTILISATEUR, 11 ROLE
REGROUPE_HABILITATION, 1N ROLE, 0N HABILITATION
OUVRE_SESSION, 1N UTILISATEUR, 0N SESSION
ENROLE_MFA, 1N UTILISATEUR, 01 MFA_TOKEN
GENERE_AUDIT, 1N UTILISATEUR, 0N LOG_AUDIT_MEDICAL

PATIENT: id_patient, nom, prenom, date_naissance
DOSSIER_MEDICAL: id_dossier, date_creation
ADMISSION: id_admission, statut, date_entree
ALLERGIE: id_allergie, libelle, criticite
PRESCRIPTION: id_prescription, date_emission, accuse_reception
OBSERVATION: id_observation, contenu, horodatage
TICKET_FILE_ATTENTE: id_ticket, horodatage, statut

POSSEDE, 1N PATIENT, 11 DOSSIER_MEDICAL
PREND, 1N PATIENT, 0N TICKET_FILE_ATTENTE
EFFECTUE, 1N PATIENT, 0N ADMISSION
OCCUPE, 0N ADMISSION, 01 CHAMBRE
CONTIENT_ALLERGIE, 1N DOSSIER_MEDICAL, 0N ALLERGIE
CONTIENT_PRESCRIPTION, 1N DOSSIER_MEDICAL, 0N PRESCRIPTION
CONTIENT_OBSERVATION, 1N DOSSIER_MEDICAL, 0N OBSERVATION
DETERMINE_REGIME, 1N DOSSIER_MEDICAL, 11 REGIME_ALIMENTAIRE
EMISE_PAR, 1N PRESCRIPTION, 0N UTILISATEUR
ROUTEE_VERS, 1N PRESCRIPTION, 0N UTILISATEUR

CHAMBRE: id_chambre, statut, version
REGIME_ALIMENTAIRE: id_regime, restrictions
STOCK: id_stock, quantite, seuil_alerte
REPAS_JOURNALIER: id_repas, date, quantite_prevue
VEHICULE: id_vehicule, immatriculation
RESERVATION_VEHICULE: id_reservation, date_debut, date_fin

DETERMINE_REPAS, 1N ALLERGIE, 0N REGIME_ALIMENTAIRE
GENERE_PREVISION, 1N REGIME_ALIMENTAIRE, 0N REPAS_JOURNALIER
FAIT_OBJET_RESERVATION, 1N VEHICULE, 0N RESERVATION_VEHICULE

DOCUMENT: id_document, type, version
PARTAGE_DOCUMENT: id_partage, service_destinataire, date_partage
DEPOSE, 1N UTILISATEUR, 0N DOCUMENT
EST_PARTAGE_VIA, 1N DOCUMENT, 0N PARTAGE_DOCUMENT
RATTACHE_RH, 0N DOCUMENT, 01 EMPLOYE
RATTACHE_MEDICAL, 0N DOCUMENT, 01 DOSSIER_MEDICAL

EMPLOYE: id_employe, nom
CONTRAT: id_contrat, type_contrat
PLANNING: id_planning, periode
TICKET_INFORMATIQUE: id_ticket_it, statut
REFERENTIEL: id_referentiel, service, cle, valeur

SIGNE, 1N EMPLOYE, 0N CONTRAT
EST_AFFECTE, 1N EMPLOYE, 0N PLANNING
DECLARE_TICKET_IT, 1N UTILISATEUR, 0N TICKET_INFORMATIQUE
```

![](images/dossier.pdf-0078-02.png)

Compte tenu du nombre d'entités impliquées, le modèle est aussi présenté par zone fonctionnelle plutôt que d'un seul bloc : le cœur métier (patient et dossier médical), la logistique et la restauration, l'identité et la sécurité, puis le volet documentaire et RH. Ce découpage facilite la lecture sans rien retirer à la cohérence d'ensemble, chaque zone restant reliée aux autres par les clés étrangères qui traversent les schémas.

##### Schème #1 – Cœur métier : Patient & Dossier médical

```mocodo
PATIENT: id_patient, nom, prenom, date_naissance
DOSSIER_MEDICAL: id_dossier, date_creation
ADMISSION: id_admission, statut, date_entree
ALLERGIE: id_allergie, libelle, criticite
PRESCRIPTION: id_prescription, date_emission, accuse_reception

OBSERVATION: id_observation, contenu, horodatage

POSSEDE, 1N PATIENT, 11 DOSSIER_MEDICAL
EFFECTUE, 1N PATIENT, 0N ADMISSION
CONTIENT_ALLERGIE, 1N DOSSIER_MEDICAL, 0N ALLERGIE
CONTIENT_PRESCRIPTION, 1N DOSSIER_MEDICAL, 0N PRESCRIPTION
CONTIENT_OBSERVATION, 1N DOSSIER_MEDICAL, 0N OBSERVATION
```

![](images/dossier.pdf-0079-02.png)

##### Schème #2 – Logistique & Restauration

```mocodo
CHAMBRE: id_chambre, statut, version
REGIME_ALIMENTAIRE: id_regime, restrictions
REPAS_JOURNALIER: id_repas, date, quantite_prevue
ALLERGIE: id_allergie, libelle, criticite
ADMISSION: id_admission, statut, date_entree

OCCUPE, 0N ADMISSION, 01 CHAMBRE
DETERMINE_REPAS, 1N ALLERGIE, 0N REGIME_ALIMENTAIRE
GENERE_PREVISION, 1N REGIME_ALIMENTAIRE, 0N REPAS_JOURNALIER
```

![](images/dossier.pdf-0079-06.png)

##### Schème #3 – Identité & Sécurité

```mocodo
UTILISATEUR: id_utilisateur, nom, identifiant_federe, statut
ROLE: id_role, libelle
HABILITATION: id_habilitation, ressource, niveau_acces
SESSION: id_session, date_debut, date_expiration
LOG_AUDIT_MEDICAL: id_log, action, horodatage

POSSEDE_ROLE, 1N UTILISATEUR, 11 ROLE
REGROUPE_HABILITATION, 1N ROLE, 0N HABILITATION
OUVRE_SESSION, 1N UTILISATEUR, 0N SESSION
GENERE_AUDIT, 1N UTILISATEUR, 0N LOG_AUDIT_MEDICAL
```

![](images/dossier.pdf-0080-01.png)

##### Schème #4 – Documentaire & RH

```mocodo
DOCUMENT: id_document, type, version
EMPLOYE: id_employe, nom
CONTRAT: id_contrat, type_contrat

DEPOSE, 1N EMPLOYE, 0N DOCUMENT
RATTACHE_RH, 0N DOCUMENT, 01 EMPLOYE
SIGNE, 1N EMPLOYE, 0N CONTRAT
```

#### 6.2. Modèle logique des données (MLD)

Le modèle conceptuel a fixé ce qui existe dans le domaine métier et la nature de ses liens, sans se préoccuper de la manière dont ces données seront techniquement stockées. Le modèle logique fait le pas suivant : chaque entité devient une table, chaque attribut devient une colonne typée, et chaque association devient soit une clé étrangère (cardinalité 0,n / 1,n d'un côté), soit une table de jonction lorsque l'association elle-même porte des données ou relie deux entités en n,n .

C'est également à ce niveau que se traduit la décision d'architecture retenue (ADR-003) : chaque table est rattachée au schéma PostgreSQL du module métier qui la possède, conformément au principe d'isolation des données par module — aucune table n'est partagée directement entre schémas, tout accès inter-module passant par l'interface publique du module propriétaire.

```mocodo
DB: montvert
```

├── schema: admission │   └── sejours, chambres, files_attente ├── schema: dossier_medical

│   └── patients, allergies, prescriptions, historique ├── schema: soins │   └── actes, plannings_soins, traceabilite ├── schema: restauration │   └── menus, stocks, previsions_repas ├── schema: logistique │   └── chambres_etat, stocks_entretien, tickets ├── schema: rh │   └── personnels, plannings, contrats ├── schema: parc_auto │   └── vehicules, reservations, entretien ├── schema: support_it │   └── tickets, incidents │ ├── schema: identite_acces        -- transversal │   └── utilisateurs, roles, permissions, sessions ├── schema: audit                 -- transversal, immuable │   └── access_logs, change_logs, rgpd_requests, compliance_events └── schema: notifications         -- transversal └── alertes, templates, historique_envois

Le MCD et le diagramme de classes regroupent les entités par « zones de sens » (Identité & Sécurité, Médical & Soins, Logistique & Restauration, Documentaire, Administratif & RH) — pratique pour la lecture du diagramme, mais ce ne sont PAS les modules architecturaux.

L'architecture réelle (ADR-003) découpe autrement — selon 11 bounded contexts — et une même « zone » du MCD peut se répartir sur plusieurs schémas de base de données distincts. Voici la correspondance exacte :

|**Sur le diagramme (zone)**|**Entité**|**Schéma PostgreSQL réel**|
|---|---|---|
|Identité & Sécurité|UTILISATEUR, ROLE, HABILITATION, SESSION, MFA_TOKEN|identite_acces|
|Identité & Sécurité|LOG_AUDIT_MEDICAL, LOG_DLP|audit|
|Médical & Soins|PATIENT, DOSSIER_MEDICAL, ALLERGIE, PRESCRIPTION, OBSERVATION, REGIME_ALIMENTAIRE|dossier_medical|
|Médical & Soins|ADMISSION, TICKET_FILE_ATTENTE|admission|
|_(actes infirmiers,_ _non représentés_ _explicitement sur_ _ce MCD)_|—|soins|
|Logistique & Restauration|CHAMBRE|admission(référentiel)**+** logistique(état temps réel) — une seule entité MCD se scinde en deux tables réelles|
|Logistique & Restauration|STOCK|scindé :restauration.stocks (alimentaire) vs logistique.stocks_entretien|
|Logistique & Restauration|REPAS_JOURNALIER|restauration|
|Logistique & Restauration|VEHICULE, RESERVATION_VEHICULE|parc_auto|
|Documentaire|DOCUMENT, PARTAGE_DOCUMENT|schéma GED dédié (à créer, non listé dans les 11 schémas ADR-003)|
|Administratif & RH|EMPLOYE, CONTRAT, PLANNING|rh|
|Administratif & RH|REFERENTIEL|rh(ou distribué par module — point encore ouvert)|
|Administratif & RH|TICKET_INFORMATIQUE|support_it|
|_(non représenté_ _sur ce MCD)_|alertes, templates, historique_envois|notifications|

Le modèle logique traduit chaque entité du MCD en table réelle, rattachée au schéma PostgreSQL du module qui la possède (cf. tableau de correspondance ci-dessus). Prenons le schéma dossier_medical comme exemple de méthode, avant de dérouler l'ensemble des dix autres schémas.

##### Schéma dossier_medical

**Entités MCD concernées :** PATIENT, DOSSIER_MEDICAL, ALLERGIE, PRESCRIPTION, OBSERVATION, REGIME_ALIMENTAIRE

|**Table**|**Colonnes**|**Clés / Contraintes**|
|---|---|---|
|patients|id_patient, nom, prenom, date_naissance|PK id_patient|
|dossier_medical|id_dossier, date_creation, id_patient|PK id_dossier, FK id_patient → patients (UNIQUE)|
|allergies|id_allergie, libelle, criticite, id_dossier|PK id_allergie, FK id_dossier → dossier_medical|
|prescriptions|id_prescription, date_emission, accuse_reception, id_dossier, id_medecin, id_infirmier|PK id_prescription, FK id_dossier → dossier_medical, FK id_medecin/id_infirmier → identite_acces.utilisateurs|
|historique|id_observation, contenu, horodatage, id_dossier|PK id_observation, FK id_dossier → dossier_medical_(traduit l'entité_ _OBSERVATION)_|
|regime_alimentaire|id_regime, restrictions, id_dossier|PK id_regime, FK id_dossier → dossier_medical (UNIQUE)|

##### Ce que révèle cet exemple sur la méthode de traduction :

- Chaque entité du MCD devient une table dans le schéma correspondant — PATIENT → patients , DOSSIER_MEDICAL → dossier_medical , etc. Les noms passent au pluriel et en minuscules, convention SQL courante.

- La cardinalité 1,1 / 1,1 entre PATIENT et DOSSIER_MEDICAL se traduit par une clé étrangère id_patient posée côté dossier_medical , avec une contrainte UNIQUE : cela garantit qu'un patient ne possède jamais plus d'un dossier, exactement comme le MCD l'impose.

- L'entité PRESCRIPTION , qui porte deux associations distinctes vers UTILISATEUR ( EMISE_PAR , ROUTEE_VERS ), devient une table avec deux clés étrangères séparées ( id_medecin , id_infirmier ) plutôt qu'une seule — impossible de fusionner ces deux rôles dans une seule colonne sans perdre l'information métier.

- Une clé étrangère peut pointer vers un autre schéma : prescriptions.id_medecin référence identite_acces.utilisateurs , pas une table interne au schéma dossier_medical . Conformément à l'ADR-003, cette lecture inter-schéma passera par l'interface publique du module identite_acces au moment de l'implémentation, plutôt que par une jointure SQL directe.

- L'entité OBSERVATION du MCD est matérialisée sous le nom de table historique — un exemple où le nom de la table physique diffère légèrement de celui de l'entité conceptuelle, sans changer la structure.

#### 6.3. Modèle physique des données (MPD) & dictionnaire de données

Le modèle logique a fixé les tables, leurs colonnes et leurs clés étrangères sans se prononcer sur les types SQL réels, les contraintes de validation ni les index. Le modèle physique fait ce dernier pas : c'est la traduction en code PostgreSQL exécutable, avec les types précis, les contraintes CHECK / UNIQUE / NOT NULL , et les valeurs par défaut. Cette section reprend le schéma dossier_medical comme extrait représentatif, avant le script de création complet (§ annexe).

**Extrait — Schéma dossier_medical**

CREATE TABLE dossier_medical.patients (

id_patient      UUID PRIMARY KEY DEFAULT gen_random_uuid(),

nom             VARCHAR(150) NOT NULL, prenom          VARCHAR(150) NOT NULL, date_naissance  DATE NOT NULL, ins             CHAR(15) UNIQUE );

CREATE TABLE dossier_medical.dossier_medical (

id_dossier      UUID PRIMARY KEY DEFAULT gen_random_uuid(), date_creation   TIMESTAMP NOT NULL DEFAULT now(), id_patient      UUID UNIQUE NOT NULL

REFERENCES dossier_medical.patients(id_patient)

);

CREATE TABLE dossier_medical.allergies ( id_allergie     UUID PRIMARY KEY DEFAULT gen_random_uuid(), libelle         VARCHAR(150) NOT NULL, criticite       VARCHAR(10) NOT NULL CHECK (criticite IN ('faible', 'elevee', 'vitale')),

id_dossier      UUID NOT NULL

REFERENCES dossier_medical.dossier_medical(id_dossier) );

CREATE TABLE dossier_medical.prescriptions (

id_prescription     UUID PRIMARY KEY DEFAULT gen_random_uuid(), date_emission       TIMESTAMP NOT NULL DEFAULT now(), accuse_reception    BOOLEAN NOT NULL DEFAULT false, id_dossier          UUID NOT NULL REFERENCES dossier_medical.dossier_medical(id_dossier), id_medecin          UUID NOT NULL REFERENCES identite_acces.utilisateurs(id_utilisateur), id_infirmier        UUID NOT NULL REFERENCES identite_acces.utilisateurs(id_utilisateur) );

CREATE TABLE dossier_medical.regime_alimentaire (

id_regime       UUID PRIMARY KEY DEFAULT gen_random_uuid(), restrictions    VARCHAR(255), id_dossier      UUID UNIQUE NOT NULL REFERENCES dossier_medical.dossier_medical(id_dossier) );

CREATE INDEX idx_allergies_dossier ON dossier_medical.allergies(id_dossier); CREATE INDEX idx_prescriptions_medecin ON dossier_medical.prescriptions(id_medecin); CREATE INDEX idx_prescriptions_infirmier ON dossier_medical.prescriptions(id_infirmier);

#### 6.4. Dictionnaire de données — champs sensibles ou notables

|**Champ**|**Type**|**Contrainte / Index**|**Source**|
|---|---|---|---|
|patients.ins|CHAR(15)|UNIQUE, chiffré au repos|Identité Nationale de Santé — donnée sensible RGPD art. 9|
|allergies.criticite|ENUM (faible, elevee, vitale)|NOT NULL|Saisie déclarative Accueil/Médecin|
|dossier_medical.id_patient|UUID|UNIQUE, FK → patients|Garantit la cardinalité 1,1 du MCD (un patient = un seul dossier)|
|prescriptions.id_medecin/ id_infirmier|UUID|FK → identite_acces.utilisateurs (inter-schéma)|Lecture via l'interface publique du module Identité (ADR-003)|
|regime_alimentaire.id_dossier|UUID|UNIQUE, FK → dossier_medical|Un dossier ne détermine qu'un seul régime actif|

##### Points d'attention physiques :

- ins est indexé en UNIQUE mais chiffré applicativement avant écriture — l'unicité porte sur la valeur chiffrée, pas sur le NIR en clair, pour éviter toute fuite par inférence d'index.

- criticite est contraint par un CHECK plutôt qu'un type ENUM PostgreSQL natif, pour rester facilement extensible sans migration de type si une nouvelle valeur devait être ajoutée.

- Les deux index sur prescriptions ( id_medecin , id_infirmier ) anticipent les requêtes fréquentes « liste des prescriptions à valider » côté infirmier et « prescriptions émises » côté médecin (lien F3.2).

### 7. Gestion et exploitation des données massives

#### 7.1. Qualification du projet au regard des 5V

Le SI de Mont Vert manipule aujourd'hui un volume de données modeste et parfaitement maîtrisable par une architecture relationnelle classique : ~350 patients/semaine, 180 lits, 50-80 sessions utilisateur en pic, un volume de stockage PostgreSQL estimé à quelques dizaines de gigaoctets sur 3 ans (cf. Dossier d'architecture, § Sobriété). L'analyse selon les 5V confirme ce constat plutôt que de l'écarter par principe :

|**V**|**Situation Mont Vert**|**Seuil de bascule Big Data**|**Conclusion**|
|---|---|---|---|
|Volume|Quelques dizaines de Go sur 3 ans|> 100 Go BDD / > 1 To stockage objet|Très en dessous|
|Vélocité|Événements métier ponctuels (admission, allergie, prescription) — pas de flux continu|> 1 000 événements/s soutenus|Sans commune mesure|
|Variété|Données structurées uniquement (patients, admissions, documents indexés)|Mix tables/JSON/logs/images/audio|Homogène|
|Véracité|Source unique par domaine (un module = un schéma, une source de vérité)|Sources hétérogènes, doublons|Non concerné|
|Valeur|Utilité opérationnelle directe (soins, conformité) — pas d'exploitation analytique à grande échelle en phase 1|ROI extractible par analyse massive|Reporting classique suffisant|

**Conclusion phase 1 :** aucun des cinq critères n'est atteint, et leur combinaison ne justifie pas une architecture Big Data (Data Lake, Lambda/Kappa, traitement distribué Spark). Une base relationnelle PostgreSQL avec schémas isolés par module (ADR-003) répond intégralement aux besoins actuels — introduire une stack Big Data aujourd'hui serait une complexité ajoutée sans valeur, contraire à la logique de sobriété retenue pour l'architecture (monolithe modulaire plutôt que microservices, cf. § 5.1).

#### 7.2. Anticipation — deux trajectoires de croissance identifiées

Le rejet de l'architecture Big Data en phase 1 n'est pas définitif : deux évolutions, déjà anticipées dans le Dossier d'architecture, pourraient à terme faire basculer un ou plusieurs V au-delà du seuil.

##### 1. Migration du monolithe modulaire vers des microservices

L'architecture retenue (§ 5.1) est explicitement positionnée comme une étape maîtrisée, pas nécessairement définitive : si la clinique croît (plusieurs sites, mutualisation avec d'autres établissements, ouverture à des partenaires externes), le bus d'événements _in-process_ actuel (ADR-004) devrait être remplacé par un broker externe (Kafka, RabbitMQ). Ce changement transformerait mécaniquement la **vélocité** : des événements qui restent aujourd'hui internes au processus ( PatientAdmis , AllergieUpdated ) circuleraient alors sur le réseau, à un volume et une fréquence bien supérieurs si plusieurs établissements alimentent le même flux. Les bounded contexts déjà définis (§ 5.1, Dossier d'architecture § 6) faciliteraient précisément cette transition, puisqu'ils correspondraient directement aux futurs services indépendants.

##### 2. Accumulation des journaux d'audit et de sécurité

Le schéma audit (append-only, rétention minimale de 12 mois — cf. F1.3, ADR-003) est structurellement conçu pour ne jamais purger ses données. Sur une exploitation de 10 ans ou plus, avec 100% des accès aux données de santé journalisés en temps réel (SLO § architecture), le **volume** cumulé de LOG_AUDIT_MEDICAL et LOG_DLP peut croître significativement sans commune mesure avec le reste de la base transactionnelle — d'autant plus si des équipements biomédicaux connectés (déjà présents dans l'existant, cf. Annexe IT-3, ~30 équipements IP sans supervision temps réel aujourd'hui) venaient à être supervisés en continu, ce qui introduirait un flux d'événements à une **vélocité** proche du seuil de bascule.

#### 7.3. Stratégie retenue

Plutôt que de déployer un Data Lake par anticipation — ce qui irait à l'encontre du principe de sobriété budgétaire de la phase 1 (200 000 € TTC) — la stratégie consiste à ne pas fermer la porte :

- Le schéma audit est dès la conception isolé dans son propre schéma PostgreSQL, avec permissions dédiées (écriture par tous les modules, lecture DPO/DSI uniquement) : cette séparation logique permettra, le jour où le volume l'exigera, de migrer uniquement ce schéma vers un entrepôt adapté (time-series ou columnar), sans toucher au reste du SI.

- Le pattern outbox retenu pour le bus d'événements (ADR-004, mitigation du risque R5) constitue déjà une file d'événements persistée : c'est la même brique technique qui permettrait, en cas de montée en charge, de brancher un connecteur vers un broker externe sans réécrire la logique métier.

- Toute extension future devra respecter la même exigence de souveraineté déjà posée pour l'hébergement (HDS, hors Cloud Act) : un éventuel entrepôt de données massives resterait hébergé au sein de l'UE, chez un prestataire certifié.

Cette lecture correspond au cas 1 identifié par la méthodologie de référence : un projet qui ne manipule pas de données massives aujourd'hui, mais dont l'architecture est posée de façon à ne pas nécessiter de refonte si un besoin réel émergeait.

### 8. Sécurité, RGPD et Accessibilité PSH

#### 8.1. Sécurité technique

L'état des lieux du système actuel (Dossier technique, Annexes IT-3 à IT-5) a révélé des failles concrètes, pas théoriques : des comptes génériques partagés entre plusieurs personnes, des clés USB contenant des données patients perdues, un VPN sans double authentification, une messagerie encore en TLS 1.0. Chaque mesure retenue ici répond directement à l'un de ces constats, plutôt que d'appliquer une checklist de sécurité générique.

Le MFA devient obligatoire pour tout accès distant et tout compte à privilèges, sans exception possible — c'est la réponse directe à l'absence actuelle de second facteur sur le VPN et l'administration. Les comptes génériques disparaissent : chaque utilisateur est identifié nominativement, et ses droits sont définis par son rôle métier (médecin, infirmier, accueil) plutôt que par un compte partagé bricolé au fil du temps. Les échanges réseau passent en TLS 1.3, ce qui met fin à la version obsolète héritée d'Exchange 2013. Les données de santé les plus sensibles — allergies, prescriptions, identité de santé du patient — sont chiffrées au repos, pas seulement protégées par un mot de passe applicatif. Et pour éviter que l'incident des clés USB perdues ne se reproduise, un dispositif de prévention de fuite de données bloque par défaut les transferts non autorisés vers un support externe.

Enfin, toute action sur une donnée sensible laisse une trace : un journal d'audit immuable enregistre qui a fait quoi et quand, conservé au moins douze mois, ce qui permet à la fois de détecter un usage anormal et de répondre aux obligations réglementaires en cas de contrôle.

#### 8.2. RGPD

Les données manipulées par le SI de Mont Vert ne sont pas des données personnelles ordinaires : ce sont des données de santé, une catégorie que le RGPD protège plus strictement que le reste (article 9). Cela change la manière dont le projet doit être pensé, pas seulement les mesures techniques à cocher.

Concrètement, chaque champ sensible du système — l'identité de santé du patient, ses allergies, ses prescriptions — est rattaché à une justification légale claire : la plupart relèvent de la mission de soin elle-même, d'autres d'une obligation légale de conservation. Ces données ne sont pas gardées indéfiniment : le dossier médical suit la durée légale de conservation propre

au secteur de la santé, les journaux d'audit sont conservés douze mois, et les données RH suivent la durée du contrat de travail plus les délais légaux applicables.

Le patient garde aussi des droits sur ses propres données — les consulter, les faire corriger, demander leur effacement dans les limites permises par la loi. Ces droits sont déjà prévus pour les salariés dans le CDC fonctionnel (F8.3) ; il reste à les formaliser explicitement pour les patients, ce qui n'est pas encore fait à ce stade.

Avant toute mise en production, une analyse d'impact (DPIA) devra être menée : traiter les données de santé de 350 patients par semaine constitue, par sa nature et son volume, un traitement à risque au sens du RGPD, qui ne peut pas être déployé sans cette étude préalable. Enfin, l'hébergement du système devra être certifié HDS — une exigence déjà posée dans le choix d'architecture (§ 5) et qui découle directement de cette même sensibilité des données.

#### 8.3. Accessibilité PSH

L'accessibilité n'est pas traitée ici comme une case réglementaire à cocher, mais comme une réponse à un constat déjà fait sur le terrain : le personnel de la clinique présente des niveaux de compétence numérique très hétérogènes, et une partie des utilisateurs (agents d'entretien, personnel de nuit, personnel plus âgé) pourrait être en difficulté face à une interface mal pensée — avec le même risque déjà observé ailleurs dans le projet : un outil trop complexe finit par être contourné, et le personnel retourne au papier.

Le niveau visé est le RGAA AA, le niveau standard attendu pour ce type de service. En pratique, cela veut dire des contrastes de couleur suffisants pour rester lisible même dans une pièce mal éclairée, la possibilité de naviguer entièrement au clavier sur les écrans les plus utilisés (admission, saisie d'allergie, prescription), une structure de page cohérente que les technologies d'assistance peuvent interpréter correctement, et une compatibilité réelle avec les lecteurs d'écran pour les utilisateurs malvoyants.

Cette exigence est vérifiée par deux moyens complémentaires : un audit automatisé intégré directement dans le processus de développement, qui détecte les régressions dès qu'elles apparaissent, et une relecture manuelle sur les parcours les plus critiques, qu'aucun outil automatique ne peut entièrement remplacer. Et parce qu'une interface accessible ne sert à rien si le mode d'emploi ne l'est pas, la documentation destinée aux utilisateurs suit les mêmes exigences que l'application elle-même.

### 9. Rapport d'évaluation des risques techniques

#### 9.1. Résumé exécutif

Sur les six risques techniques identifiés pour la phase 1, deux atteignent un niveau de criticité qui impose une contre-mesure validée avant toute mise en production : l'échec de la migration

des données existantes (Access, Excel, dossiers papier) et une cyber-attaque visant les données de santé. Les quatre autres risques restent à un niveau maîtrisable moyennant une atténuation planifiée, sans bloquer le calendrier.

Aucun risque n'est aujourd'hui classé comme définitivement accepté sans contre-mesure : la logique retenue est de traiter en priorité ce qui touche à la donnée de santé et à la continuité de service, et de documenter explicitement ce qui reste en observation plutôt que de le passer sous silence.

#### 9.2. Méthode

Chaque risque est évalué selon deux axes — sa probabilité d'occurrence et son impact s'il se réalise — puis positionné sur une échelle qualitative simple (Faible / Moyenne / Élevée pour la probabilité ; Faible / Moyen / Élevé / Critique pour l'impact), plus lisible pour la suite du projet qu'une notation chiffrée à elle seule. La combinaison des deux donne la criticité, représentée par un code couleur :

- 🟢 **Faible** — risque surveillé, sans action immédiate nécessaire

- 🟠 **Moyenne** — atténuation recommandée, planifiée dans le calendrier du projet

- 🔴 **Élevée** — atténuation obligatoire avant mise en production

Les risques retenus ci-dessous ne sont pas génériques : chacun découle directement d'une contrainte réelle du projet Mont Vert — l'état de l'existant (Dossier technique), le budget et l'échéance (Note de cadrage), ou un choix architectural déjà pris (§ 5, § 7).

#### 9.3. Matrice des risques techniques

|**ID**|**Risque**|**Probabilité**|**Impact**|**Criticité**|**Stratégie**|
|---|---|---|---|---|---|
|RT-1|Échec de la migration des données existantes (Access, Excel, papier)|Moyenne|Élevé|🔴|Atténuer|
|RT-2|Cyber-attaque sur les données de santé|Moyenne|Critique|🔴|Atténuer|
|RT-3|Qualification AI Act du module prédictif (F5.3) non aboutie|Moyenne|Élevé|🟠|Éviter / Transférer|
|RT-4|Retard ou indisponibilité de l'hébergeur HDS souverain|Faible|Élevé|🟠|Transférer|
|RT-5|Dette technique liée à la coexistence transitoire (SI actuel ↔ nouveau SI)|Moyenne|Moyen|🟠|Atténuer|
|RT-6|Dépendance à un prestataire unique (marché santé tendu)|Moyenne|Moyen|🟠|Atténuer|

#### 9.4. Plan de mitigation détaillé

##### RT-1 — Échec de la migration des données existantes

Les applications héritées (Stock-Cuisine, Parc Auto-Lite, partages \\FS01\* ) reposent sur des bases Access locales et des fichiers Excel non structurés (Dossier technique, Annexes IT-4/IT-9) — une migration mal maîtrisée peut entraîner une perte de données ou une interruption de service pendant la bascule.

- _Mesure préventive_ : audit exhaustif de l'existant (déjà réalisé, Annexes IT-1 à IT-10), scripts de validation post-migration comparant volumétrie et intégrité avant/après.

- _Mesure curative_ : période de double saisie transitoire, permettant de revenir à l'ancien système en cas d'anomalie détectée.

- _Responsable_ : DSI, avec validation Direction Générale sur le calendrier de bascule.

- _Indicateur de suivi_ : taux d'écart détecté lors des scripts de validation, à zéro avant validation définitive de la migration.

##### RT-2 — Cyber-attaque sur les données de santé

Le rapport de l'ARS (Annexe 5) alerte explicitement sur l'insuffisance actuelle de la cybersécurité de la clinique — ce risque n'est pas hypothétique, il est déjà signalé par une autorité externe.

- _Mesure préventive_ : dispositif DLP, chiffrement au repos des données sensibles (§ 7.1), test d'intrusion (pentest) avant mise en production.

- _Mesure curative_ : plan de reprise d'activité testé (RTO < 4h, § 6), souscription d'une cyberassurance couvrant l'incident.

- _Responsable_ : DSI / RSSI désigné, DPO informé en cas d'incident avéré.

- _Indicateur de suivi_ : nombre de vulnérabilités critiques détectées lors du pentest, résolues avant le 1er janvier 2027.

#### 9.5. Risques résiduels acceptés

Deux points restent volontairement non totalement mitigés en phase 1, avec une justification explicite plutôt qu'un silence :

- **RT-3 (qualification AI Act)** : plutôt que de développer le module prédictif logistique (F5.3) sans cadre réglementaire clarifié, la Direction accepte de **reporter** cette fonctionnalité tant que le dossier de qualification n'est pas finalisé — le risque n'est pas mitigé techniquement, il est neutralisé en retirant la fonctionnalité du périmètre engagé de la phase 1.

- **RT-6 (dépendance à un prestataire unique)** : le marché des prestataires certifiés HDS reste restreint ; un double sourcing complet dès la phase 1 dépasserait le budget de 200 000 € disponible. Ce risque est accepté à ce stade par la Direction Générale, sous réserve d'une clause de pénalités contractuelle et d'une veille sur les alternatives.

#### 9.6. Calendrier de revue

Les risques classés 🔴 (RT-1, RT-2) sont revus **mensuellement** jusqu'à la mise en service, en comité de pilotage. Les risques 🟠 sont revus à chaque **jalon majeur** du projet (fin de migration, validation de l'hébergement, revue budgétaire). L'ensemble de la matrice est reconsidéré à chaque montée de version majeure du SI, conformément au plan de maintenance (§ 8 suivant).

### 10. Plan de développement logiciel

#### 10.1. Vérification des proportions MoSCoW héritées du CDC fonctionnel

Avant de séquencer quoi que ce soit, un contrôle s'impose : la matrice de traçabilité (§ 2) n'a pas été redéfinie ici, elle est reprise telle quelle. Sur les 25 fonctionnalités du CDC fonctionnel :

|**Priorité**|**Nombre**|**Proportion**|
|---|---|---|
|Must Have|16 (F1.1–F1.3, F2.1–F2.3, F3.1–F3.3, F4.1–F4.3, F5.1, F6.1, F6.2, F7.1)|64 %|
|Should Have|8 (F5.2, F6.3, F7.2, F7.3, F7.4, F8.1, F8.2, F8.3)|32 %|
|Could Have|1 (F5.3)|4 %|

La proportion s'écarte légèrement de la règle indicative des 60/20/20 : le Should Have est plus élevé (32 % contre 20 %) et le Could Have quasi inexistant (4 % contre 20 %). Cet écart s'explique par la nature du projet : dans un établissement de santé sous contrainte réglementaire forte (RGPD art. 9, HDS, ARS), très peu de fonctions peuvent être reléguées à un simple confort différable — même le pilotage RH ou le ticketing informatique (Should) restent nécessaires à court terme. Ce n'est donc pas un défaut d'arbitrage, mais une conséquence assumée du contexte métier.

#### 10.2. Découpage en phases (paliers)

Contrairement au découpage précédent — qui faisait de la GED une étape intermédiaire avant le dossier patient — la logique retenue ici part du terrain : sans authentification sécurisée, rien n'est possible ; et une fois l'accès sécurisé, ce qui fait tourner la clinique au quotidien, c'est le dossier patient et la capacité de l'Accueil, du Médecin et de l'Infirmier à interagir avec lui. Tout le reste — GED, logistique, RH, ticketing — est utile mais vient après, par ordre décroissant de nécessité opérationnelle immédiate.

P1 — Authentification & autorisation (socle sécurité)

↓

P2 — Dossier patient & interactions (Accueil, Médecin, Infirmier)

↓

P3 — Fonctions complémentaires (GED, logistique, RH, ticketing…)

↓ (conditionnel)

P4 — Assistant IA de diagnostic cardiologique (ECG)

|**Phase**|**Contenu (codes**|**MoSCoW**|**Pré-requis**|**Jalon**|
|---|---|---|---|---|
||**CDC-F)**|**dominant**|**techniques**||
|**P1 — Authentification & autorisation**|F1.1 (identité fédérée), F1.2 (MFA), F1.3 (audit/chiffrement), F7.1 (comptes/rôles)|Must|Aucun — c'est le socle|T1 2026|
|**P2 — Dossier patient & interactions**|F2.1–F2.3 (admission, chambre, file d'attente), F3.1–F3.3 (allergies, prescriptions, dossier patient)|Must|P1 (authentification et RBAC opérationnels)|T2 2026|
|**P3 — Fonctions complémentaires** _(par ordre_ _résiduel)_|F4.1–F4.3 (GED), F5.1–F5.2 (stocks, repas/parc auto), F6.1–F6.3 (DLP, hébergement/PRA, supervision), F7.2–F7.4, F8.1–F8.3 (RH, ticketing)|Must / Should|P1 + P2|T3–T4 2026|
|**P4 — Assistant IA diagnostic cardiologique (ECG)** _(conditionnel)_|F5.3_(à requalifier —_ _remplace la prévision_ _logistique)_|Could|P2 stabilisé**+** volume de données ECG historisées suffisant**+** qualification AI Act **risque élevé**(aide à la décision médicale)**+** validation médicale préalable|Phase 2 — non daté, conditionné|

#### 10.3. Dépendances explicites entre lots

- **F1.1 (identité fédérée) avant tout** — inchangé, aucun module ne peut fonctionner sans authentification et RBAC opérationnels.

- **Dossier patient avant tout le reste du métier** — la GED, la logistique et le RH peuvent tous, à des degrés divers, référencer ou s'appuyer sur le dossier patient (ex. document rattaché au dossier médical, régime alimentaire dérivé d'une allergie) : le construire en second, juste après l'authentification, évite de développer des fonctions périphériques avant d'avoir l'objet central qu'elles sont censées enrichir.

- **Historisation ECG avant le module IA** — un assistant de diagnostic ne peut être entraîné ni validé sans un volume suffisant de tracés ECG historisés et annotés ; ce prérequis remplace l'ancien "entrepôt logistique" et est en réalité plus exigeant, puisqu'il touche à une aide à la décision médicale et non à une simple prévision opérationnelle.

#### 10.4. Méthode de conduite retenue

Méthode de conduite retenue (inchangé dans son principe — cascade pour le cadrage/recette, sprints pour la réalisation), avec une nuance supplémentaire pour P4 : un module d'IA à risque élevé au sens de l'AI Act (aide au diagnostic médical, et non plus simple prévision logistique) nécessitera une validation clinique formelle en plus de la recette habituelle — un cardiologue référent devra valider les performances du modèle avant toute mise à disposition, même en phase 2.

### 11. Plan de maintenance avec tests de conformité (dates précises)

#### 11.1. Les quatre types de maintenance (ISO/IEC 14764)

Un plan limité au correctif — attendre qu'un bug remonte pour le corriger — ne suffit pas pour un système manipulant des données de santé 24/7. Les quatre types de maintenance sont donc couverts dès la conception du plan, chacun avec sa propre équipe et son propre rythme :

|**Type**|**Définition**|**Exemple à Mont Vert**|**Équipe**|**Rythme**|
|---|---|---|---|---|
|**Corrective**|Corriger les défauts détectés en production|Bug sur le routage nominatif d'une prescription (F3.2)|DSI interne|Continu, selon SLA d'incident (voir 10.4)|
|**Adaptative**|S'adapter à un changement d'environnement|Migration vers une version majeure de .NET, mise à jour Active Directory|DSI + prestataire|Selon calendrier LTS des dépendances|
|**Perfective**|Améliorer performance/ergonomie sans nouvelle fonctionnalité|Optimisation d'une requête PostgreSQL lente sur le dossier patient|DSI interne|Trimestriel|
|**Préventive**|Anticiper les défauts futurs|Renouvellement d'une dépendance|DSI + veille|Continu (veille) + revue|
|||avant sa fin de vie annoncée|technique|trimestrielle|

#### 11.2. Engagement de service (SLA)

|**Indicateur**|**Cible**|**Mesure**|
|---|---|---|
|Disponibilité|99,9 % (24/7 — la clinique ne ferme jamais)|Monitoring uptime en continu|
|RPO (perte de données maximale tolérée)|< 1h|Fréquence de sauvegarde|
|RTO (temps de reprise)|< 4h|Test PRA périodique (voir 10.3)|
|Délai de prise en compte incident critique|< 15 min|Astreinte (voir 10.4)|

11.3. Calendrier des audits de conformité — dates précises

|**Audit / test**|**Norme**|**Date**|**Fréquence**|
|---|---|---|---|
|Pentest sécurité|OWASP Top 10|**10 décembre 2026**|Avant mise en production, puis annuel|
|Audit RGAA (accessibilité)|RGAA 4.1 / WCAG2.2 AA|**15 décembre 2026**|Avant go-live, puis semestriel (audit manuel)|
|Audit RGPD / HDS|RGPD art. 9, référentiel HDS|**15 décembre 2026**|Avant go-live, puis annuel|
|**Go-live**|—|**1er janvier 2027**|—|
|Test PRA (RTO < 4h)|Continuité de service|**5 janvier 2027**|Puis annuel|
|Audit ISO 27001 (SMSI)|ISO/IEC 27001|**15 mai 2027**|Annuel|
|Revue de capacité (BDD,|Interne|**15 décembre**|Annuel|
|coûts, hardware)||**2027**||

L'ordonnancement suit une logique délibérée : le pentest est positionné en premier pour laisser cinq jours de correction avant les audits RGAA/RGPD, eux-mêmes bouclés avant le go-live — aucune conformité ne se valide après la mise en service. Le test PRA, à l'inverse, ne peut être mené qu'après le go-live, sur un système réellement en production.

#### 11.4. Astreinte et gestion d'incident

|**Niveau**|**Définition**|**Délai de prise en compte**|**Délai de résolution cible**|
|---|---|---|---|
|**P0**|Indisponibilité totale, perte de données de santé|< 15 min|< 2h|
|**P1**|Fonctionnalité critique HS (ex. transmission d'allergie)|< 1h|< 4h|
|**P2**|Bug bloquant pour un utilisateur|< 4h|< 1 jour ouvré|
|**P3**|Bug mineur, contournement existant|< 1 jour ouvré|Prochain sprint|

#### 11.5. Tests automatisés permanents (CI/CD)

|**Type de test**|**Outil**|**Bloque la mise en production ?**|
|---|---|---|
|Tests unitaires|Framework .NET (xUnit)|Oui — seuil de couverture ≥ 80 % (voir 11.1)|
|Tests d'intégration|Postman/Newman ou équivalent|Oui|
|Scan de dépendances / secrets|Snyk, GitGuardian|Oui pour vulnérabilité critique/élevée|
|Tests d'accessibilité|axe-core|Oui si score en régression|
|Tests de charge|k6 ou équivalent|Non bloquant, alerte|

#### 11.6. Gestion des vulnérabilités et fin de support

- **Monitoring CVE continu** sur les dépendances NuGet, avec fenêtre de patch définie par criticité (CVE critique : sous 48h ; élevée : sous 7 jours).

- **Fin de vie des dépendances** : toute bibliothèque approchant sa fin de support (LTS) déclenche une action préventive avant l'échéance, pas après (cf. R3 dans l'analyse de risques architecturaux — Exchange 2013/Windows Server 2012 R2 comme contre-exemple de ce qu'il ne faut pas reproduire).

- **Communication** : toute vulnérabilité critique corrigée fait l'objet d'une information à la DSI et, si elle touche des données de santé, au DPO.

### 12. Documentation

Le plan de documentation du SI de la Clinique du Mont Vert couvre deux niveaux : une documentation technique à destination de la DSI et des prestataires, et une documentation utilisateur différenciée par rôle métier. L'ensemble est hébergé dans la GED du SI (F4.1–F4.2), accessible selon les droits RBAC de chaque profil, et maintenu à jour à chaque montée de version majeure — la disponibilité de la documentation utilisateur avant le go-live du 1er janvier 2027 conditionne d'ailleurs la bascule effective des équipes vers le nouveau système.

#### 12.1. Documentation technique

|**Document**|**Contenu**|**Audience**|
|---|---|---|
|Dossier d'architecture|Diagrammes C4 (niveaux 1 à 3 — contexte, conteneurs, composants), ADR-002 à ADR-004 (langage, base de données, communication inter-modules), schéma des modules du monolithe (bounded contexts)|DSI, équipe IT, prestataires|
|Documentation des schémas de base de données|MCD, MLD, MPD par schéma PostgreSQL (identite_acces, dossier_medical, admission, logistique, restauration, rh, parc_auto, support_it, audit, notifications), dictionnaire de données|DSI, développeurs|
|Procédures d'exploitation (runbooks)|Redémarrage du backend modulaire, rejeu des événements en file (pattern outbox), rotation des certificats TLS 1.3, restauration PostgreSQL, gestion des alertes de supervision|Équipe IT|
|Plan de Reprise d'Activité (PRA)|Procédure de basculement vers le site de secours, RTO cible inférieur à 4 heures, rôles et responsabilités lors d'une activation, critères de retour en production, compte rendu du test PRA du 5 janvier 2027|DSI, Direction Générale|
|Documentation de sécurité|Politique de sécurité du SI, matrice RBAC par rôle, procédure de notification CNIL (72 heures), résultats du pentest du 10 décembre 2026, registre des traitements RGPD, rapport d'audit RGPD/HDS du 15 décembre 2026|DSI, DPO|

#### 12.2. Documentation utilisateur par rôle

Les compétences numériques du personnel sont hétérogènes (250 salariés, profils allant du médecin à l'agent d'entretien) — un constat déjà posé dans le dossier technique AS-IS et repris dans le choix d'accessibilité (section 7.3). Chaque guide est donc limité aux fonctionnalités réellement accessibles par ce rôle, adapté au terminal utilisé (postes Windows, MacBooks pour les médecins après intégration au domaine, tablettes Android MDM pour les soignants), et conforme au niveau RGAA AA visé — sa conformité est vérifiée lors du même audit d'accessibilité que l'application, le 15 décembre 2026.

|**Rôle**|**Périmètre fonctionnel documenté**|
|---|---|
|Médecin|Consultation du dossier patient, prescription nominative (F3.2), saisie d'allergie (F3.1), consultation de l'historique (F3.3)|
|Infirmier|Liste des soins à effectuer, accusé de réception d'une prescription, ajout d'observation au dossier (tablette Android)|
|Accueil / admissions|Enregistrement d'admission (F2.1), affectation de chambre (F2.2), file d'attente numérique (F2.3)|
|Cuisine et restauration|Consultation des régimes et allergies du jour, suivi des stocks alimentaires et alertes (F5.1)|
|Ressources humaines|Gestion des dossiers salariés dématérialisés (F8.1), plannings et absences (F8.2), traitement des demandes de droits RGPD (F8.3)|
|Entretien et hygiène|Consultation et mise à jour du statut des chambres, signalement de maintenance|
|Parc automobile|Réservation de véhicule, suivi de l'entretien (F5.2)|
|Service informatique (DSI)|Administration des comptes et habilitations (F7.1), paramétrage des référentiels (F7.2), gestion des tickets (F7.4)|
|DPO|Tableau de bord conformité (F7.3), registre des traitements, procédure de notification CNIL|
