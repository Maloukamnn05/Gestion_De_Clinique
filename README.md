# Gestion de clinique — Clinique EMSI

Application web de gestion de clinique réalisée en ASP.NET Core MVC et SQL Server dans le cadre du projet .NET de la classe **4IIR-19**.

| Élément | Valeur |
|---|---|
| Équipe | Manni Malak et Elorf Soumia |
| Échéance | 31 décembre 2026 |
| Données d’exemple | Fictives |

## Fonctionnalités

- Gestion des patients avec recherche par nom, téléphone ou e-mail, note administrative distincte des notes cliniques, modification et suppression confirmée lorsque l’historique le permet.
- Annuaire médecin par spécialité et statut actif ; planification avec contrôles de références, validation de date future et blocage des conflits de créneau.
- Dossiers médicaux avec historique ; seuls les médecins peuvent créer/modifier les comptes rendus, et chaque médecin est limité à ses propres rendez-vous pour ces écritures.
- Filtres de rendez-vous par date et statut ; listes de personnel et annuaires recherchables.
- Authentification ASP.NET Core Identity avec les rôles Administrateur, Médecin, Secrétaire/Réceptionniste et Assistant médical.
- Connexion en deux étapes : l’utilisateur choisit d’abord son rôle ; la page de connexion s’ouvre ensuite pour ce rôle. Aucun rôle n’est sélectionné par défaut.
- Identifiants du personnel au domaine `@clinique.local` ; les champs d’identifiant restent lisibles et les champs de mot de passe sont masqués par défaut avec une commande pour afficher ou masquer leur contenu.
- Vérification des rôles au niveau des contrôleurs et changement obligatoire du mot de passe temporaire à la première connexion.
- Commande d’affichage/masquage disponible pour le mot de passe de connexion et les champs de changement ou de création d’un mot de passe temporaire.
- Espace administrateur avec des pages distinctes pour le tableau de bord, les comptes, les premières connexions, les comptes désactivés, les fiches du personnel et le pointage.
- Fiches du personnel avec fonction, date d’entrée, contrat et spécialité des médecins.
- Pointage par personne et par date : présent, en retard, absent ou en congé, avec heures d’arrivée et de départ.
- Interface responsive avec une barre latérale professionnelle, une navigation adaptée aux rôles et un affichage mobile repliable.
- Jeu de démonstration SQL opt-in avec noms fictifs, courriels patients `@example.test`, rendez-vous, consultations d’exemple et pointages ; aucune donnée n’est injectée automatiquement ni présentée comme réelle.

## Répartition du travail

| Membre | Responsabilités principales |
|---|---|
| **Manni Malak** | Modèle de données SQL Server et Entity Framework Core, Identity et rôles, authentification et changement de mot de passe, contrôleurs métier, fiches RH et règles de pointage. |
| **Elorf Soumia** | Maquettes et cohérence visuelle, vues MVC et navigation par rôle, adaptation mobile, revue des parcours utilisateur, documentation et préparation de la démonstration. |

Les deux membres réalisent ensemble l’intégration, les revues croisées et la validation des parcours avant la remise.

## Sprints jusqu’à la remise

Le calendrier et les charges suivent le cahier des charges : **72 h estimées par personne** (4 × 20 h, puis 4 h de livraison). Les heures sont du travail projet, pas des heures de présence en clinique.

| Sprint / période | Manni Malak | Elorf Soumia | Charge / personne | État de référence au 14/12 |
|---|---|---|---:|---|
| Sprint 1 · 03–09/12 | Inventaire MVC, entités, périmètre, critères et revue du cahier des charges. | Parcours utilisateur, besoins d’interface, exigences et cohérence documentaire. | 4 j × 2 h = 8 h | Terminé : cadrage, cahier des charges et périmètre MVP. |
| Sprint 2 · 10–16/12 | Modèle relationnel, scripts SQL versionnés, Identity, rôles et protections de données. | Connexion, déconnexion, layout, navigation par rôle et vérification des formulaires. | 5 j × 4 h = 20 h | En cours : revue du schéma, notes administratives, journal des migrations et contrôles d’accès. |
| Sprint 3 · 17–23/12 | CRUD patient/médecin, recherche, droits de compte et persistance. | Parcours rendez-vous/consultation, lecture seule secrétaire et vérification des refus d’accès. | 5 j × 4 h = 20 h | À réaliser/revoir : terminer les scénarios fonctionnels et valider les données fictives. |
| Sprint 4 · 24–30/12 | Vérification des comptes, règles serveur et intégration de la version candidate. | Revue de connexion/déconnexion, rôles, dossiers médicaux et documentation utilisateur. | 5 j × 4 h = 20 h | À réaliser : stabilisation, correction et dossier de validation. |
| Livraison · 31/12 | Compiler, vérifier la base et présenter architecture/protections. | Vérifier les parcours, finaliser le guide et présenter la démonstration. | 1 j × 4 h = 4 h | Remise finale du MVP et des livrables. |

**Total prévisionnel : 72 h par personne, 144 h pour l’équipe.** L’état est mis à jour après vérification, sans assimiler une tâche simplement codée à un parcours validé.

## Technologies et prérequis

- Visual Studio Community avec le SDK .NET 10.
- SQL Server et SQL Server Management Studio (SSMS).
- Git pour le travail collaboratif.

## Installation locale

1. Cloner le dépôt puis ouvrir `Gestion_De_Clinique.slnx` dans Visual Studio.
2. Depuis le dossier du projet, créer ou mettre à niveau la base SQL Server :

   ```powershell
   sqlcmd -S localhost -E -b -f 65001 -i Database/InitialSchema.sql
   sqlcmd -S localhost -E -b -f 65001 -i Database/IdentitySchema.sql
   sqlcmd -S localhost -E -b -f 65001 -i Database/PersonnelSchema.sql
   sqlcmd -S localhost -E -b -f 65001 -i Database/Migrations/20261214_AddPatientAdministrativeNotes.sql
   ```

3. Vérifier `ConnectionStrings:ClinicDatabase` dans `appsettings.json` et adapter le nom de l’instance SQL Server si nécessaire.
   Si la base contient déjà les anciens comptes du personnel en `@clinique.test`, appliquer une seule fois la migration `Database/Migrations/20261215_DemoAccountEmailsLocal.sql` avant de lancer l’application. Elle met à jour les identifiants de connexion existants vers `@clinique.local` sans modifier les adresses fictives des patients (`@example.test`).
4. Configurer les secrets locaux avec `dotnet user-secrets set`. L’identifiant User Secrets du projet est déjà défini dans le fichier `.csproj`. Chaque membre conserve ses propres mots de passe de démonstration localement ; ne les ajoutez ni au README ni à Git.
5. Restaurer les packages puis lancer le projet avec le profil HTTPS de Visual Studio.

Les scripts SQL sont additifs et consignent leurs versions dans `dbo.DatabaseMigrations`. Les instructions détaillées, les contraintes et le jeu fictif sont dans [`Database/README.md`](Database/README.md). Pour charger le jeu après le premier lancement qui crée les profils médecins, exécuter `Database/DemoData.sql` manuellement.

Un tableau de correspondance entre les besoins F01–F08, les contrôleurs et les scénarios de vérification est maintenu dans [`docs/Validation/Scenarios_de_validation.md`](docs/Validation/Scenarios_de_validation.md). Le suivi des tâches et des dates de sprint est dans [`docs/Suivi_Sprints.md`](docs/Suivi_Sprints.md).

## Secrets et comptes de démonstration

ASP.NET Core User Secrets stocke les mots de passe hors du dépôt. Pour chaque compte de démonstration créé au démarrage, configurer localement son e-mail et son mot de passe temporaire. Les rôles initiaux sont : administrateur, quatre médecins, trois secrétaires et trois assistants médicaux. Les sections sont `AdminBootstrap`, `DoctorBootstrap`, `DoctorSecondBootstrap`, `DoctorThirdBootstrap`, `DoctorFourthBootstrap`, `SecretaryBootstrap`, `SecretarySecondBootstrap`, `SecretaryThirdBootstrap`, `MedicalAssistantBootstrap`, `MedicalAssistantSecondBootstrap` et `MedicalAssistantThirdBootstrap`. Pour chaque compte, renseigner `Email`, `Password`, `FirstName`, `LastName`, `JoinedAt` (`AAAA-MM-JJ`) et `ContractType` (`CDI` ou `CDD`) ; un profil médecin requiert aussi `Specialty`. Le mot de passe temporaire doit comporter au moins 10 caractères, avec majuscule, minuscule, chiffre et symbole. Les comptes nouvellement créés doivent le changer à leur première connexion.

Les cinq profils supplémentaires de démonstration sont Imane Berrada (dermatologie), Hamza Chraibi (cardiologie), Salma Bennani (secrétariat), Aya Mansouri et Omar Fassi (assistance médicale). Leurs e-mails de connexion utilisent le domaine local `@clinique.local`. Chaque poste qui exécute l’application doit configurer ses propres secrets ; les mots de passe ne sont jamais partagés par Git. Sur une base créée avec les anciens comptes en `.test`, appliquer `Database/Migrations/20261215_DemoAccountEmailsLocal.sql` avant le prochain démarrage.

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
