# Clinique EMSI — Gestion d'une clinique

Projet académique de la classe **4IIR-19** (année 2026–2027) · Malak Manni et Soumia Elorf.

Application web ASP.NET Core MVC, Entity Framework Core, ASP.NET Core Identity et SQL Server. L'objectif est d'organiser la clinique par pôles, centraliser les parcours de gestion et limiter les accès selon les fonctions.

> **Quel code utiliser ?** La version intégrée de référence est [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak), avec [`refonte-poles-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/refonte-poles-malak) comme branche de revue. `develop` reste l'intégration historique et `master` la version stable historique tant que les PR ne sont pas fusionnées. Les branches fonctionnelles sont des jalons cumulatifs : elles ne contiennent pas toutes la refonte finale. Consulter leur README dédié ci-dessous. Ce README commun ne signifie pas que toutes les fonctionnalités sont disponibles dans chaque branche.

## Périmètre et organisation

| Pôle / espace | Finalité |
|---|---|
| Administratif | Comptes, personnel, pointage, plannings et gardes |
| Direction | Pilotage et indicateurs |
| Médical | Consultations, dossiers, prescriptions, laboratoire, radiologie et bloc opératoire |
| Soins | Hospitalisations, chambres et lits, urgences et assistance médicale |
| Financier | Facturation, paiements et assurances |
| Médico-technique | Pharmacie, équipements, fournisseurs et maintenance |
| Espace patients | Accès utilisateur individuel ; réintégration du portail patient local à valider |

La version intégrée cible **21 modules fonctionnels**, dont **13 modules métier complémentaires** : prescriptions, hospitalisations, chambres/lits, urgences, laboratoire, radiologie, pharmacie, bloc opératoire, équipements, fournisseurs, facturation/paiements, assurances et plannings. Le catalogue comporte **7 pôles et 23 rôles**. Notifications privées et profil utilisateur sont transversaux. L'application utilise exclusivement des données de démonstration fictives dans le cadre académique.

## Architecture

- `Controllers/` : règles métier, autorisations, validation et orchestration.
- `Models/` : entités et relations.
- `Data/` : DbContext, catalogue de rôles et pôles, mapping SQL Server et initialisation Identity.
- `ViewModels/` : modèles dédiés aux formulaires et affichages.
- `Views/`, `ViewComponents/` et `wwwroot/` : interface Razor, navigation, composants et ressources statiques ; CSS d'origine conservés lors de la refonte.
- `Database/` : schéma initial, migrations SQL transactionnelles et guide de migration locale.
- `docs/`, `tests/`, `.github/workflows/` : conception, recette et automatisation des vérifications.

Flux : navigateur → contrôleur MVC → validation et autorisation côté serveur → Entity Framework Core → SQL Server → vue Razor. Identity gère les comptes et les rôles. La sélection pôle → rôle → identifiants ne remplace pas le contrôle des droits côté serveur. Les nouvelles tables sont préfixées `Pole` ; les notifications individuelles sont rattachées à l'utilisateur.

## Branches, responsabilités et suivi

Chaque branche dispose de son guide README détaillé (périmètre, chemins réels du jalon, état, procédure locale et critères d'acceptation). Les issues restent ouvertes jusqu'à la validation des tâches.

| Branche | Responsable | Périmètre | Guide et issue |
|---|---|---|---|
| [`base-donnees-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/base-donnees-malak) | Malak Manni | Migration SQL locale et intégrité du schéma | [README](docs/branches/base-donnees-malak/README.md) · [#4](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/4) |
| [`authentification-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/authentification-malak) | Malak Manni | Connexion et sélection pôle → rôle → identifiants | [README](docs/branches/authentification-malak/README.md) · [#2](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/2) |
| [`gestion-comptes-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/gestion-comptes-malak) | Malak Manni | Administration des comptes et rattachement aux pôles | [README](docs/branches/gestion-comptes-malak/README.md) · [#1](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/1) |
| [`gestion-personnel-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/gestion-personnel-malak) | Malak Manni | Gestion du personnel et rattachement organisationnel | [README](docs/branches/gestion-personnel-malak/README.md) · [#3](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/3) |
| [`pointage-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/pointage-malak) | Malak Manni | Pointage, présence et contrôles RH | [README](docs/branches/pointage-malak/README.md) · [#7](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/7) |
| [`modules-metier-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/modules-metier-malak) | Malak Manni | 13 modules complémentaires et paiements | [README](docs/branches/modules-metier-malak/README.md) · [#5](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/5) |
| [`patients-rendez-vous-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/patients-rendez-vous-soumia) | Soumia Elorf | Parcours patients et rendez-vous avec droits contextualisés | [README](docs/branches/patients-rendez-vous-soumia/README.md) · [#6](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/6) |
| [`dossiers-medicaux-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/dossiers-medicaux-soumia) | Soumia Elorf | Accès sécurisé aux dossiers et consultations | [README](docs/branches/dossiers-medicaux-soumia/README.md) · [#8](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/8) |
| [`interface-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/interface-soumia) | Soumia Elorf | Cohérence des interfaces et des maquettes | [README](docs/branches/interface-soumia/README.md) · [#12](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/12) |
| [`navigation-par-role-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/navigation-par-role-soumia) | Soumia Elorf | Navigation par pôle et contrôle des autorisations | [README](docs/branches/navigation-par-role-soumia/README.md) · [#10](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/10) |
| [`tableau-bord-notifications-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/tableau-bord-notifications-soumia) | Soumia Elorf | Tableaux de bord, statistiques et notifications privées | [README](docs/branches/tableau-bord-notifications-soumia/README.md) · [#11](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/11) |
| [`experience-utilisateurs-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/experience-utilisateurs-malak) | Malak Manni | Profil personnel et expérience de tous les utilisateurs | [README](docs/branches/experience-utilisateurs-malak/README.md) · [#9](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/9) |
| [`documentation-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/documentation-soumia) | Soumia Elorf | Documentation technique, UML et dossier de validation | [README](docs/branches/documentation-soumia/README.md) · [#13](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/13) |
| [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) | Malak Manni | Version intégrée du MVP et recette de bout en bout | [README](docs/branches/sprint-mvp-malak/README.md) · [#16](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/16) |
| [`refonte-poles-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/refonte-poles-malak) | Malak Manni | Revue transversale de la refonte par pôles | [README](docs/branches/refonte-poles-malak/README.md) · [#15](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/15) |
| [`develop`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/develop) | Malak Manni & Soumia Elorf | Intégration des branches fonctionnelles dans develop | [README](docs/branches/develop/README.md) · [#14](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/14) |
| [`master`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/master) | Malak Manni & Soumia Elorf | Préparation de la livraison stable | [README](docs/branches/master/README.md) · [#17](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/17) |

## Installation et développement local (version intégrée uniquement)

**Prérequis :** Visual Studio Community / SDK .NET 10, SQL Server, SSMS, Windows PowerShell 5.1 et Git.

1. Cloner le dépôt ou récupérer la branche intégrée depuis Git. Préserver les changements non publiés : ne pas écraser une copie de travail contenant le portail patient ou les tâches locales.
2. Ouvrir `Gestion_De_Clinique.slnx`. Vérifier l'instance SQL Server et la base `GestionCliniqueDb`.
3. Pour **une base existante**, arrêter l'application puis suivre [le guide de migration locale](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Ne pas relancer les scripts de démonstration ou réinitialiser la base.
   
   ```powershell
   .\Database\ApplyLocalMigration.ps1 -ServerInstance "Malouka"
   # Appliquer uniquement après le diagnostic réussi et l'arrêt de l'application :
   .\Database\ApplyLocalMigration.ps1 -ServerInstance "Malouka" -Apply
   ```

   Le lanceur effectue un diagnostic lecture seule, une sauvegarde COPY_ONLY vérifiée et une migration transactionnelle. Adapter le nom d'instance au nom réellement affiché dans SSMS. Les données de la base ne sont pas stockées sur GitHub.
4. Pour une **nouvelle base de test vide**, exécuter les scripts initiaux dans l'ordre décrit dans le guide Database, puis la migration. N'ajouter que des données fictives ; le script de démonstration est facultatif et ne doit pas être appliqué sur une base réelle.
5. Configurer localement la chaîne `ConnectionStrings:ClinicDatabase` via .NET User Secrets. Exemple pour une instance Windows locale vérifiée :
   
   ```powershell
   dotnet user-secrets set "ConnectionStrings:ClinicDatabase" "Server=Malouka;Database=GestionCliniqueDb;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
   dotnet restore
   dotnet build -c Release
   dotnet run
   ```

   Chaque membre utilise sa propre instance et ses propres secrets. Les identifiants et mots de passe ne doivent jamais être ajoutés à Git. Les sections Bootstrap historiques (`AdminBootstrap`, `DoctorBootstrap`, `SecretaryBootstrap`, `MedicalAssistantBootstrap` et variantes) sont configurées localement si nécessaires. Après création de compte temporaire, vérifier le changement obligatoire de mot de passe.

## Validation et état de la refonte

| Contrôle | Dernier résultat vérifié avant mise à jour documentaire |
|---|---|
| Vérifications structurelles des 7 pôles / 23 rôles / 17 tables | Réussies |
| Compilation .NET Release | [Réussie](https://github.com/Maloukamnn05/Gestion_De_Clinique/actions/runs/51562082402) |
| Migration SQL Server sur base jetable, exécutée deux fois | [Réussie](https://github.com/Maloukamnn05/Gestion_De_Clinique/actions/runs/51562082339) |
| Migration sur SQL Server Windows de Malak | À exécuter après sauvegarde et diagnostic |
| Recette visuelle et fonctionnelle de tous les profils | À effectuer sur l'application locale |
| Rapprochement du portail patient local non publié | À vérifier avant la livraison |

Résultats associés au commit de code `8943d77`, pas à une recette complète du poste Windows. Consulter les contrôles courants sur [GitHub Actions](https://github.com/Maloukamnn05/Gestion_De_Clinique/actions).

```powershell
python tests/check_poles.py
dotnet restore
dotnet build Gestion_De_Clinique.csproj --no-restore -c Release
```

Voir [les scénarios de recette](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/docs/Validation/Recette_Poles.md), [la refonte par pôles](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/docs/Refonte_Poles.md), [le suivi des sprints](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/docs/Suivi_Sprints.md) et [les modèles UML](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/docs/UML/README.md).

## Collaboration et intégration GitHub

- Les branches fonctionnelles ouvrent leurs PR vers `develop`. La version stable sera revue par une PR `develop → master` après la recette et l'intégration.
- Les branches sont des jalons cumulatifs. Plusieurs PR peuvent donc contenir des commits déjà présents dans une autre PR. Examiner les dépendances et ne pas fusionner indépendamment des changements redondants. `sprint-mvp-malak` est le candidat complet à privilégier pour la revue intégrée.
- Les deux membres effectuent une revue croisée, selon [CODEOWNERS](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/.github/CODEOWNERS). Les issues décrivent les manipulations, preuves et critères à terminer. L'ouverture d'une PR ne signifie pas que les tests locaux ont été réalisés.
- Ne jamais publier de mot de passe, de chaîne contenant des secrets, de fichier .bak, de données médicales réelles ni de répertoires bin/obj.

**Date de remise de référence : 31 décembre 2026.** Le calendrier initial de travail reste documenté dans le suivi des sprints. Le projet est pédagogique, non destiné à une exploitation clinique réelle sans validation réglementaire et organisationnelle.
