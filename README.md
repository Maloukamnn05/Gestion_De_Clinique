# Gestion de clinique — Clinique EMSI

Application web de gestion de clinique réalisée en ASP.NET Core MVC et SQL Server dans le cadre du projet .NET de la classe **4IIR-19**.

| Élément | Valeur |
|---|---|
| Équipe | Manni Malak et Elorf Soumia |
| Échéance | 31 décembre 2026 |
| Données d’exemple | Fictives |

## Fonctionnalités

- Gestion des patients, médecins, rendez-vous et dossiers médicaux.
- Authentification ASP.NET Core Identity avec les rôles Administrateur, Médecin, Secrétaire/Réceptionniste et Assistant médical.
- Vérification des rôles au niveau des contrôleurs et changement obligatoire du mot de passe temporaire à la première connexion.
- Espace administrateur avec des pages distinctes pour le tableau de bord, les comptes, les premières connexions, les comptes désactivés, les fiches du personnel et le pointage.
- Fiches du personnel avec fonction, date d’entrée, contrat et spécialité des médecins.
- Pointage par personne et par date : présent, en retard, absent ou en congé, avec heures d’arrivée et de départ.
- Interface responsive avec une navigation et des accès adaptés au rôle.

## Répartition du travail

| Membre | Responsabilités principales |
|---|---|
| **Manni Malak** | Modèle de données SQL Server et Entity Framework Core, Identity et rôles, authentification et changement de mot de passe, contrôleurs métier, fiches RH et règles de pointage. |
| **Elorf Soumia** | Maquettes et cohérence visuelle, vues MVC et navigation par rôle, adaptation mobile, revue des parcours utilisateur, documentation et préparation de la démonstration. |

Les deux membres réalisent ensemble l’intégration, les revues croisées et la validation des parcours avant la remise.

## Sprints jusqu’à la remise

Charge prévue : **3 heures par jour et par membre**. Les heures ci-dessous sont des estimations de travail projet, pas des heures de présence en clinique.

| Période | Jours / charge par membre | Manni Malak | Elorf Soumia | Livrable de la semaine |
|---|---:|---|---|---|
| **14–20 décembre 2026** | 5 jours · 15 h chacune | Vérifier le schéma SQL, les relations RH, les rôles, les règles d’accès et la configuration de démarrage sur une base propre. | Parcourir les pages administrateur séparées, améliorer les formulaires et tableaux personnel/pointage, vérifier les affichages responsives. | Base reproductible et parcours RH cohérents. |
| **21–27 décembre 2026** | 5 jours · 15 h chacune | Valider les cas limites du pointage, les dates, contrats, spécialités, désactivation et réactivation des comptes. Corriger les règles métier et la persistance. | Revue des parcours par rôle (administrateur, médecin, secrétaire et assistant médical), cohérence des messages, labels et états vides. | Parcours par rôle relus et données de démonstration cohérentes. |
| **28–31 décembre 2026** | 4 jours · 12 h chacune | Intégration finale, corrections bloquantes, vérification d’installation et instructions de base de données. | Revue d’interface finale, README et cahier des charges, scénario de démonstration et préparation de la remise. | Version intégrée prête pour la remise du **31 décembre 2026**. |

**Total planifié : 14 jours et 42 heures par membre.** Les travaux de chaque sprint sont partagés lors de la revue hebdomadaire et les écarts sont notés avant de commencer le sprint suivant.

## Technologies et prérequis

- Visual Studio Community avec le SDK .NET 10.
- SQL Server et SQL Server Management Studio (SSMS).
- Git pour le travail collaboratif.

## Installation locale

1. Cloner le dépôt puis ouvrir `Gestion_De_Clinique.slnx` dans Visual Studio.
2. Depuis le dossier du projet, créer ou mettre à niveau la base SQL Server :

   ```powershell
   sqlcmd -S localhost -E -b -i Database/InitialSchema.sql
   sqlcmd -S localhost -E -b -i Database/IdentitySchema.sql
   sqlcmd -S localhost -E -b -i Database/PersonnelSchema.sql
   ```

3. Vérifier `ConnectionStrings:ClinicDatabase` dans `appsettings.json` et adapter le nom de l’instance SQL Server si nécessaire.
4. Configurer les secrets locaux avec `dotnet user-secrets set`. L’identifiant User Secrets du projet est déjà défini dans le fichier `.csproj`. Chaque membre conserve ses propres mots de passe de démonstration localement ; ne les ajoutez ni au README ni à Git.
5. Restaurer les packages puis lancer le projet avec le profil HTTPS de Visual Studio.

Les scripts SQL sont additifs et peuvent être rejoués pour préparer une base. `InitialSchema.sql` crée les tables métier ; les deux autres scripts ajoutent Identity, les rôles et les tables RH/pointage.

## Secrets et comptes de démonstration

ASP.NET Core User Secrets stocke les mots de passe hors du dépôt. Pour chaque compte de démonstration créé au démarrage, configurer localement son e-mail et son mot de passe temporaire. La section administrateur utilise `AdminBootstrap:Email` et `AdminBootstrap:Password`. Les sections personnel sont `DoctorBootstrap`, `DoctorSecondBootstrap`, `SecretaryBootstrap`, `SecretarySecondBootstrap` et `MedicalAssistantBootstrap` ; pour un profil du personnel, ajouter `Email`, `Password`, `FirstName`, `LastName`, `JoinedAt` (`AAAA-MM-JJ`) et `ContractType`. Un profil médecin requiert également `Specialty`. Les mots de passe doivent comporter au moins 10 caractères, avec majuscule, minuscule, chiffre et symbole.

Exemple de configuration locale de l’administrateur — remplacer la valeur illustrative du mot de passe et ne jamais la committer :

```powershell
dotnet user-secrets set "AdminBootstrap:Email" "admin@clinique.local"
dotnet user-secrets set "AdminBootstrap:Password" "<mot-de-passe-temporaire-local>"
dotnet user-secrets set "AdminBootstrap:DisplayName" "Administratrice"
```

Les comptes nouvellement créés doivent changer leur mot de passe à leur première connexion. Utiliser uniquement des données fictives pour la démonstration.

## Base de données

Les scripts, détails des tables et règles d’accès sont décrits dans [`Database/README.md`](Database/README.md). Le schéma comprend les patients, médecins, rendez-vous, consultations, utilisateurs et rôles Identity, profils du personnel et pointages. Les données d’une instance SQL locale ne sont pas synchronisées par Git ; chaque collaboratrice initialise sa propre base à partir des scripts.

## Modèles UML

Le dossier de remise, les diagrammes PDF, leurs sources PlantUML modifiables et le guide de lecture détaillé sont disponibles dans [`docs/UML/`](docs/UML/README.md). L’archive complète est [`docs/UML/Dossier_UML_Gestion_De_Clinique.zip`](docs/UML/Dossier_UML_Gestion_De_Clinique.zip).

## Collaboration GitHub

- Dépôt privé partagé avec les deux membres de l’équipe.
- `master` contient la version stable. `develop` est la branche d’intégration ; les branches de travail partent de `develop` et sont réparties par fonctionnalité :

  | Branche | Responsable | Périmètre |
  |---|---|---|
  | `base-donnees-malak` | Manni Malak | Schéma SQL, relations, scripts de création et configuration de la base (travail déjà réalisé). |
  | `authentification-malak` | Manni Malak | Connexion, changement obligatoire du mot de passe, verrouillage et règles d’accès par rôle (`AccountController`, `Program.cs`, `Data/`). |
  | `gestion-comptes-malak` | Manni Malak | Création et administration des comptes, rôles, premiers accès et comptes désactivés (`UsersController`, `Views/Users/`). |
  | `gestion-personnel-malak` | Manni Malak | Profils du personnel, contrats, dates d’entrée et spécialités (`PersonnelController`, `Models/StaffProfile.cs`). |
  | `pointage-malak` | Manni Malak | Présences, retards, absences, congés et heures d’arrivée/de départ (`AttendanceController`, `Models/AttendanceRecord.cs`). |
  | `interface-soumia` | Elorf Soumia | Palette, identité visuelle, responsive et cohérence des vues (`wwwroot/css/`, vues partagées). |
  | `navigation-par-role-soumia` | Elorf Soumia | Barre latérale, navigation et accès visibles selon le rôle (`Views/Shared/`). |
  | `patients-rendez-vous-soumia` | Elorf Soumia | Parcours et écrans de gestion des patients et rendez-vous (`Views/Patients/`, `Views/Appointments/`). |
  | `dossiers-medicaux-soumia` | Elorf Soumia | Parcours de consultation des dossiers médicaux (`Views/MedicalRecords/`, `Views/Consultations/`). |
  | `tableau-bord-notifications-soumia` | Elorf Soumia | Tableau de bord, notifications et retours visuels (`Views/Dashboard/`, `ViewComponents/`). |
  | `documentation-soumia` | Elorf Soumia | README, cahier des charges, procédure d’installation et préparation de la démonstration. |

- Le projet fonctionnel actuel sert de socle commun : les modules existants restent présents dans chaque branche de travail, afin que l’application reste lançable. Chaque membre modifie uniquement le périmètre indiqué, puis ouvre une pull request vers `develop`. Le fichier [`.github/CODEOWNERS`](.github/CODEOWNERS) associe les chemins aux comptes GitHub et demande leur revue lorsque ces fichiers sont modifiés. Après intégration et vérification du projet, ouvrir une pull request de `develop` vers `master` pour la remise stable.
- Ne pas committer de mots de passe, de clés, de paramètres personnels, de fichiers `bin/` ou `obj/`.
- Décrire dans chaque pull request les écrans ou règles concernés et le mode de vérification.
