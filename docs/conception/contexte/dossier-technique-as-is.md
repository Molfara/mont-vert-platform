## Clinique du Mont Vert 

**==> picture [452 x 302] intentionally omitted <==**

## _**Informatique - Dossier technique**_ 

**==> picture [94 x 93] intentionally omitted <==**

Septembre 2024 - Ne pas diffuser 

## **Introduction** 

En tant que responsable informatique de la Clinique du Mont Vert, j’ai la responsabilité de garantir la continuité et la sécurité de nos systèmes d’information, tout en accompagnant la transformation numérique de l’établissement. Ce dossier technique a pour objectif de dresser un état des lieux précis de l’infrastructure existante, d’en identifier les points forts et les faiblesses, et de mettre en lumière les risques auxquels nous sommes actuellement exposés. 

La clinique fonctionne aujourd’hui avec un système hétérogène, composé d’outils bureautiques, de serveurs vieillissants et d’applications métiers développées au fil du temps. Si cette organisation nous a permis d’assurer nos missions jusqu’ici, elle montre désormais ses limites face aux nouvelles exigences en matière de qualité de service, de conformité réglementaire et de cybersécurité. 

Nous faisons face à des enjeux critiques : fiabiliser la gestion des données patients, centraliser les échanges entre services, renforcer la sécurité et préparer l’intégration de solutions innovantes, notamment dans le domaine de l’intelligence artificielle. Ce document présente donc la cartographie actuelle de notre système d’information : réseau, serveurs, Active Directory, permissions, sauvegardes et applications métiers. 

Il s’agit d’un support de référence destiné à la direction et aux parties prenantes du projet de modernisation. Il permettra d’orienter les choix stratégiques, de hiérarchiser les priorités et de planifier les actions nécessaires à la mise en œuvre d’un système plus robuste, sécurisé et évolutif. 

Ce travail n’a pas vocation à pointer du doigt les pratiques existantes, mais à offrir une vision claire et structurée de notre environnement technique. Il constitue une base indispensable pour construire ensemble le système d’information de demain, au service de la qualité des soins et de l’efficacité opérationnelle de la clinique. 

**Clinique du Mont Vert** Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

1 

## **Annexe IT-1 — Contexte et périmètre (rappel)** 

- Établissement : **Clinique du Mont Vert** , ~ **250 salariés** (soins, administratifs, logistique, IT). 

- Activité : médecine/chirurgie (orthopédie, cardio), **~350 patients/sem.** , **180 lits** . 

- Objectifs stratégiques : modernisation du SI, conformité RGPD/cybersécurité, amélioration du parcours patient. 

- **Mise en service visée : 1er janvier 2027** (phase 1). 

**==> picture [284 x 283] intentionally omitted <==**

**Clinique du Mont Vert** Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

2 

## **Annexe IT-2 — Topologie réseau & infrastructures (état actuel)** 

## **2.1. Accès Internet & sécurité périmétrique** 

- **Fibre pro** 500/500 Mb/s (unique lien). 

- **Pare-feu UTM** milieu de gamme (modèle 2017, firmware en retard, IPS/AV passifs, filtrage URL basique). 

- **DMZ** minimale : 1 VM “PROXY-WEB01” (Nginx) exposant l’intranet en lecture seule pour partenaires (accès IP whitelists). 

- **VPN IPsec** pour l’équipe IT uniquement, **sans MFA** (auth AD + PSK). 

- NAT 1:1 pour OWA/SMTP de l’Exchange on-prem (voir Annexe IT-4). 

## **2.2. Plan d’adressage & VLAN (segmentation sommaire)** 

- Plage interne : **10.20.0.0/16** . 

- **VLAN 10 – SERVEURS** (10.20.10.0/24) 

- **VLAN 20 – BUREAUTIQUE** (10.20.20.0/23) — postes admin/accueil/RH/cuisine/entretien. 

- **VLAN 30 – MÉDICAL** (10.20.30.0/23) — postes infirmiers, PC médecins, équipements biomédicaux IP. 

- **VLAN 40 – INVITÉS** (10.20.40.0/24) — Wi-Fi invité, **WPA2-PSK** partagé, pas de portail captif. 

- **VLAN 50 – IOT/CCTV** (10.20.50.0/24) — caméras, afficheurs, badges. 

**Constats** : ACL inter-VLAN permissives (beaucoup de ANY→ANY), absence de micro-segmentation métier ; équipements médicaux joignent parfois des partages bureautiques. 

**Clinique du Mont Vert** 

Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

3 

**==> picture [447 x 334] intentionally omitted <==**

## **2.3. Commutation & Wi-Fi** 

- 2 x cœurs L3 (stack 10G, 2018), 12 switches d’étage (1G, divers modèles), **2 switches non-managés** encore présents côté cuisine et entretien. 

- **Wi-Fi** : 18 AP (802.11ac), contrôleur virtuel ; SSID “Prod-MV” (WPA2-PSK) et “Guest-MV”. **Pas de 802.1X** ni d’assignation VLAN dynamique. 

## **2.4. Virtualisation, serveurs & stockage** 

- **ESXi-01** (2016) : 2×CPU/256 Go RAM/24 To local (RAID-5). 

- **Hyper-V-01** (2015) : 1×CPU/128 Go RAM/12 To local (RAID-10). 

- **NAS QNAP** 48 To (RAID-6) – partages SMB + dépôt sauvegardes. 

- Vieillissement matériel, absence de cluster/HA ; pas de vMotion/Live-Migration inter-sites. 

**Clinique du Mont Vert** 

Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

4 

## **Annexe IT-3 — Parc postes & périphériques** 

## **3.1. Postes utilisateurs** 

- **~220 postes Windows** : 

   - 150 **Windows 10 Pro 22H2** , 40 **Windows 11 Pro 23H2** , 30 **Windows 10 21H2** (EoS < 12 mois). 

- **Tablettes** : 35 Android (soins), **sans MDM** . 

- **MacBooks (médecins)** : 12 (macOS Sonoma), sans intégration AD, comptes locaux. 

## **3.2. Périphériques** 

- 24 imprimantes réseau (dont 8 MFP) ; 6 imprimantes USB locales (RH/accueil). 

- Environ 30 équipements biomédicaux IP (moniteurs, scopes), aucun VLAN dédié “critique” ; mises à jour logicielles irrégulières. 

## **3.3. Sécurité poste** 

- **Antivirus** : Microsoft Defender (pas d’EDR). 

- **USB** autorisés (aucune GPO de blocage) → **pertes de clés** déjà constatées. 

- **Patching** : pas de WSUS/Intune ; mises à jour “meilleure effort” par les techniciens. 

**Clinique du Mont Vert** Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

5 

## **Annexe IT-4 — Serveurs & rôles (AS-IS)** 

|**Hôte**|**OS**|**Rôle principal**|**Commentaires**|
|---|---|---|---|
|**MV-DC01**|WS|**AD DS**, DNS,**DHCP**|FSMO hébergés ici, sauvegardes|
||**2012 R2**||irrégulières.|
|**MV-DC02**|WS|AD DS, DNS|Pas de RODC ; réplication OK mais|
||**2016**||NTP erratique.|
|**MV-EX01**|WS|**Exchange 2013**|OWA/SMTP exposés ; TLS 1.0|
||2012 R2|(CAS+Mailbox)|encore activé ; pas de MFA.|
|**MV-FS01**|WS|**Fichier/Impression**|Partages \FS01\Commun, \RH,|
||2012 R2||\Patients, \Cuisine, quotas basiques ;|
||||DLP absent.|
|**MV-SQL01**|WS|**SQL Server 2016 Std**|Héberge “Planif-INF”,|
||2016||“Stock-Cuisine”, “ParcAuto”.|
|**MV-PROXY-**|Ubuntu|Nginx (DMZ)|Reverse proxy vers intranet lecture|
|**WEB01**|20.04||seule.|
|**MV-BK01**|Ubuntu|**Veeam CE**+ dépôt|Sauvegardes nightly,**pas d’externe**|
||22.04|NAS|**hors site**.|



Plusieurs “mini-bases” **SQL Express** /Access tournent aussi **sur des PC de service** (accueil, cuisine) pour des applis historiques → dette technique/risque de single-point. 

**Clinique du Mont Vert** 

Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

6 

## **Annexe IT-5 — Annuaire Active Directory (structure, comptes, GPO)** 

## **5.1. Forêt / Domaine / DNS** 

- Forêt **montvert.local** , **domaine unique** montvert.local . 

- Sites AD : “Bâtiment-Principal” seul (pas de site distant). 

- DNS intégré AD (zones montvert.local , 10.20.in-addr.arpa ). 

## **5.2. OU & groupes (schéma simplifié)** 

OU=MontVert 

- `├─` OU=Utilisateurs 

- `│ ├─` OU=Direction 

- `│ ├─` OU=Medecins 

- `│ ├─` OU=Infirmiers 

- `│ ├─` OU=Accueil 

- `│ ├─` OU=RH 

- `│ ├─` OU=Cuisine 

- `│ ├─` OU=Entretien 

- `│ ├─` OU=ParcAuto 

- `│ └─` OU=Informatique 

- `├─` OU=Postes 

- `│ ├─` OU=Admin 

- `│ ├─` OU=Soins 

- `│ ├─` OU=BackOffice 

- `│ └─` OU=Mac (non joint) 

- `└─` OU=Serveurs 

   - Groupes de base (AGDLP) : 

      - **GG_Direction** , **GG_Medecins** , **GG_Infirmiers** , **GG_Accueil** , **GG_RH** , **GG_Cuisine** , **GG_Entretien** , **GG_ParcAuto** , **GG_IT** . 

      - Groupes ressources : **SG_SHARE_RH_RW** , **SG_SHARE_PATIENTS_R** , **SG_PRINTER_ETG2** , etc. 

**Clinique du Mont Vert** 

Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

7 

## **5.3. Comptes & pratiques actuelles** 

- **Domain Admins** : 4 comptes nominatifs + 1 **compte générique** “adm_it” (utilisé en commun) → **mauvaise pratique** . 

- **Service accounts** : ~15 comptes ( **pwd “Never Expires”** , Log on locally non restreint). 

- **Passwords** : complexité activée, **longueur min 8** , rotation 180 jours ; pas de verrouillage adaptatif. 

- **MFA** : absent (VPN/OWA/administration). 

- **Mac** hors domaine (pas d’identité fédérée). 

## **5.4. GPO (extraits)** 

- Baseline sécurité partielle (Audit suc., UAC ON, SMBv1 **encore activé** sur 3 postes hérités). 

- **Pas de GPO** de blocage périphériques USB ; **pas d’écran de veille verrouillé** uniforme. 

- Mappage lecteurs : \\FS01\Commun (tous), \\FS01\RH (RH), \\FS01\Patients (Soins+Médecins). 

- Déploiement applis via GPO limité (Chrome, 7-Zip). 

**Clinique du Mont Vert** Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

Route des Aubiers - 9780 Frégouville les bains 

8 

**==> picture [452 x 339] intentionally omitted <==**

**Clinique du Mont Vert** Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

9 

## **Annexe IT-6 — Droits d’accès (RBAC “métier”) & permissions** 

## **6.1. Principes actuels (constat)** 

- Affectation des droits **par service** (groupes globaux) puis **mapping** sur des groupes de ressources (AGDLP), **mais** écarts fréquents (ajouts directs d’utilisateurs dans des ACL). 

- **Partage Patients** trop ouvert : des sous-dossiers héritent d’un **Read** pour Domain Users . 

- Droits locaux **Administrators** accordés à des utilisateurs avancés (RH, accueil) “pour dépanner”. 

## **6.2. Matrice synthétique (extrait)** 

**Ressource Propriétair Accès (aujourd’hui) Remarques e** 

\\FS01\RH RH **GG_RH** = Modify ; OK, mais **GG_Direction** = Read sous-dossiers “Paie” ont hérité d’un Read global à corriger. \\FS01\Patien Soins **GG_Infirmiers/Medecins** = Trop large ; pas de ts Read/Modify ; **GG_Accueil** = traçabilité d’accès. Read (partiel) \\FS01\Cuisin Cuisine **GG_Cuisine** = Modify ; autres = OK. e Deny Imprimantes_E IT **Tous** = Print OK. tg2 **Applications** IT **GG_Cuisine** = User ; **GG_IT** = Comptes SQL **“Stock-Cuisine”** Admin partagés. **Exchange (OWA)** IT Accès externe pour **tous** Sans MFA ; pas de (login/password) Conditional Access. 

## **Clinique du Mont Vert** 

Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

10 

## **6.3. Rôles “métier” (pour cadrer l’AS-IS)** 

- **Direction** : accès lecture à la majorité des reportings + dossiers stratégiques (partage \\FS01\Direction ). 

- **Médecins** : lecture/écriture dossiers patients numériques (scans), messagerie sécurisée interne. 

- **Infirmiers** : idem médecins + formulaires soins/traçabilité soins. 

- **Accueil** : admissions, affectation chambres (fichiers Excel), consultation allergies (lecture). 

- **RH** : données personnelles/sensibles du personnel (lecture/écriture), paie. 

- **Cuisine** : stocks, plans de menus, allergies (lecture seule), prévisions (fichiers locaux). 

- **Entretien** : plannings, états chambres, tickets papier/téléphone. 

- **Parc Auto** : réservations véhicules, dossiers assurances (partage dédié). 

- **IT** : administration globale. 

**==> picture [452 x 226] intentionally omitted <==**

**Clinique du Mont Vert** Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

11 

## **Annexe IT-7 — Messagerie & collaboration** 

- **Exchange 2013 on-prem** ( MV-EX01 ) — bases sur disque local (RAID-5). 

- OWA/ActiveSync exposés via NAT ; **aucun MFA** ; anti-spam/anti-phishing limités. 

- **Partages réseau** + mails = principaux vecteurs d’échange (pas d’outil de ticketing ; support par email/téléphone). 

- **Visio** : Teams “free” non fédéré (quelques comptes isolés), Webex occasionnel (médecins). 

- **Calendriers** : utilisés de façon hétérogène ; pas de salle/ressource standardisée. 

**Clinique du Mont Vert** Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

12 

## **Annexe IT-8 — Sauvegarde, PRA/PCA & journalisation** 

- **Sauvegardes** Veeam CE nightly (MV-DC01/02, MV-FS01, MV-SQL01, MV-EX01) vers **NAS local** ; **copie hebdo** sur disque USB rotatif (placé au coffre RH). 

- **Aucun site de secours** ; **RTO** estimé 24–72 h selon VM ; **RPO** quotidien. 

- **Journalisation** : Windows Event Logs locaux, rétention 7 jours ; pas de SIEM ; **pas** de centralisation VPN/pare-feu. 

**Clinique du Mont Vert** Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

13 

## **Annexe IT-9 — Applications “métier” (héritage)** 

- **Admissions** : Excel + Access (PC accueil), script d’export CSV quotidien vers \\FS01\Commun\Admissions . 

- **Planif-INF** : appli interne (C#) sur **MV-SQL01** (planning infirmier). 

- **Stock-Cuisine** : appli WinForms + SQL, client lourd uniquement cuisine. 

- **ParcAuto-Lite** : Access partagé (instable, lock fichiers). 

- **Aucune GED** : documents scannés dispatchés dans \\FS01\Patients et \\FS01\RH . 

**Clinique du Mont Vert** Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

14 

## **Annexe IT-10 — Principales non-conformités & risques (AS-IS)** 

1. **Contrôles d’accès** : droits trop larges sur \\FS01\Patients , comptes génériques, mots de passe de service non expirants. 

2. **Périmètre** : OWA/VPN **sans MFA** ; TLS/crypto vieillissants. 

3. **Postes** : USB non bloqués, parc hétérogène, patching non piloté. 

4. **Sauvegardes** : pas de **3-2-1** ni d’immutabilité ; PRA non testé. 

5. **Réseau** : segmentation insuffisante entre bureautique/biomédical/IoT ; AP invitée partageant le backhaul. 

6. **Dette technique** : applis Access/SQL Express “shadow IT” sur postes. 

7. **Conformité RGPD** : absence de DLP/GED ; traçabilité d’accès aux données de santé insuffisante. (ces points recoupent tes constats de cybersécurité et pertes de supports). 

**Clinique du Mont Vert** Route des Aubiers - 9780 Frégouville les bains _Document confidentiel - Ne pas diffuser_ 

15 

