# Base de données — Gestion de clinique

Le schéma initial SQL Server est défini dans `InitialSchema.sql`. Il crée la base `GestionCliniqueDb` si elle n’existe pas et ajoute les tables sans supprimer les données déjà présentes.

## Création ou mise à jour du schéma

Depuis la racine du projet, pour initialiser une base neuve dans PowerShell avec `sqlcmd` et un accès Windows à SQL Server :

```powershell
sqlcmd -S localhost -E -b -i Database/InitialSchema.sql
sqlcmd -S localhost -E -b -i Database/IdentitySchema.sql
sqlcmd -S localhost -E -b -i Database/PersonnelSchema.sql
```

Pour mettre à niveau une base déjà utilisée, exécuter `IdentitySchema.sql`, puis `PersonnelSchema.sql`. Ces scripts sont additifs et idempotents : ils ne suppriment ni ne remplacent les données existantes.

La configuration de l’application utilise le serveur local `localhost`, l’authentification Windows et la base `GestionCliniqueDb` (`appsettings.json`). Les deux membres doivent disposer de SQL Server local, ou remplacer le nom du serveur par leur instance commune.

## Tables

- `Patients` : coordonnées et informations de base du patient.
- `Doctors` : identité, spécialité et état actif du médecin.
- `Appointments` : créneau, patient, médecin, motif et statut contrôlé.
- `Consultations` : observations et diagnostic associés à un rendez-vous.
- `AspNetUsers`, `AspNetRoles` et les tables associées : comptes, rôles et associations compatibles avec ASP.NET Core Identity.
- `StaffProfiles` : fonction, date d’entrée, type de contrat, spécialité et lien vers le compte utilisateur.
- `AttendanceRecords` : présence, retard, absence ou congé, avec heures d’arrivée et de départ.

Le catalogue des rôles `Secrétaire`, `Médecin`, `Assistant médical` et `Administrateur` est créé par le script et vérifié au démarrage. Les comptes de démonstration et les fiches fictives sont initialisés depuis les sections `*Bootstrap:*` des User Secrets .NET ; les mots de passe ne sont pas conservés dans le dépôt. Sur une autre machine, définir les paramètres souhaités avant le lancement. Les autres comptes et fiches du personnel se créent dans l’application.

Tout compte créé par l’application ou l’initialiseur est marqué « changement de mot de passe requis ». À la première connexion, l’utilisateur doit définir son propre mot de passe avant d’accéder aux autres écrans. La règle est d’au moins 10 caractères, avec une majuscule, une minuscule, un chiffre et un symbole. Le script ajoute la colonne `MustChangePassword` aux bases déjà initialisées.

Les droits sont imposés côté serveur : l’administrateur gère les comptes, les fiches du personnel, contrats et pointages, sans accès aux dossiers médicaux. Le médecin peut saisir les consultations. Le médecin, la secrétaire et l’assistant médical peuvent consulter les dossiers ; seuls la secrétaire et l’administrateur peuvent créer des comptes, et l’administrateur est le seul à gérer les informations RH et le pointage. Les autres rôles n’ont pas accès à la gestion RH.

Les clés étrangères empêchent la suppression d’un patient ou médecin encore lié à des rendez-vous. Un rendez-vous annulé ou manqué libère le créneau du médecin. Une consultation au maximum peut être associée à chaque rendez-vous.

Les données médicales utilisées pendant le développement et la démonstration doivent être fictives.
