> Extrait du [Dossier d'architecture](../conception/dossier-architecture.md), section 8. La source fait foi.

# ADR-002 - Choisir de la langue principal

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

