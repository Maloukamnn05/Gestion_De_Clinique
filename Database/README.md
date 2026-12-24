# Base de données — Gestion de clinique

Le projet utilise SQL Server et EF Core. Le schéma de démarrage et les mises à niveau sont des scripts SQL idempotents versionnés, suivis dans `dbo.DatabaseMigrations`. Les scripts ajoutent les structures manquantes sans effacer les dossiers existants.

## Nouvelle base ou mise à niveau

Depuis la racine du dépôt, avec `sqlcmd` et l’authentification Windows :

```powershell
sqlcmd -S localhost -E -b -f 65001 -i Database/InitialSchema.sql
sqlcmd -S localhost -E -b -f 65001 -i Database/IdentitySchema.sql
sqlcmd -S localhost -E -b -f 65001 -i Database/PersonnelSchema.sql
sqlcmd -S localhost -E -b -f 65001 -i Database/Migrations/20261214_AddPatientAdministrativeNotes.sql
```

Ces commandes peuvent être rejouées. Pour une installation neuve, configurer les comptes de démonstration dans User Secrets puis lancer l’application une fois afin que les profils des comptes soient créés. Le script `Database/DemoData.sql` peut ensuite charger le jeu fictif. Il ne s’exécute pas automatiquement au démarrage.

```powershell
sqlcmd -S localhost -E -b -f 65001 -i Database/DemoData.sql
```

Le jeu comprend 12 dossiers patients fictifs, des rendez-vous à venir, quelques consultations explicitement pédagogiques et des pointages de démonstration. Les e-mails des patients utilisent le domaine réservé `@example.test` et les numéros sont factices ; aucune donnée médicale réelle ne doit être utilisée dans cette démonstration. Le script est rejouable sans créer de doublons de patients/rendez-vous ni de pointage à la même date.

Pour retirer uniquement les entrées marquées comme démonstration, exécuter `Database/ClearDemoData.sql`. Les patients de démonstration ayant reçu un rendez-vous non démonstratif sont conservés afin de préserver les références.

Pour mettre à jour une base existante, exécuter les scripts manquants dans l’ordre ci-dessus. Les versions exécutées sont consignées dans `dbo.DatabaseMigrations` :

Pour une base qui possède déjà les anciens comptes de démonstration en `@clinique.test`, appliquer aussi `Migrations/20261215_DemoAccountEmailsLocal.sql` avant de relancer l’application. Ce script idempotent met à jour les identifiants Identity et l’adresse liée aux profils médecins. Les nouvelles installations peuvent directement configurer les adresses `@clinique.local` dans User Secrets.

```sql
SELECT Version, Description, AppliedAtUtc
FROM dbo.DatabaseMigrations
ORDER BY Version;
```

La configuration locale par défaut utilise `Server=localhost`, l’authentification Windows et la base `GestionCliniqueDb`. Adapter le nom de serveur dans `ConnectionStrings:ClinicDatabase` si l’instance locale est nommée différemment. Chaque membre possède une base locale indépendante ; aucune donnée de patient n’est synchronisée par Git.

## Tables métier

- `Patients` : identité, coordonnées, date de naissance et note administrative facultative. La note administrative n’est pas destinée aux diagnostics.
- `Doctors` : identité, spécialité, coordonnées et indicateur d’activité.
- `Appointments` : patient, médecin, date/heure, motif et statut. Un index filtré empêche deux rendez-vous actifs pour le même médecin et le même créneau.
- `Consultations` : observations et diagnostic d’un rendez-vous ; une consultation au plus par rendez-vous.
- `StaffProfiles` : compte associé, fonction, date d’entrée, type de contrat, spécialité et statut actif.
- `AttendanceRecords` : pointage par personne et par date, heures, statut (présent, retard, absent ou congé) et note.
- `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles` et autres tables Identity : comptes, rôles, claims et jetons de sécurité.
- `DatabaseMigrations` : versions des scripts de schéma appliqués.

## Identités, rôles et données sensibles

Le catalogue de rôles est : `Administrateur`, `Médecin`, `Secrétaire` et `Assistant médical`. Les comptes de démonstration initiaux configurables sont un administrateur, quatre médecins, trois secrétaires et trois assistants médicaux. Leurs sections sont définies dans le README racine et sont configurées dans .NET User Secrets. L’initialiseur crée les comptes et leurs profils uniquement lorsque les identifiants sont configurés localement. Les autres comptes se créent dans l’application par l’administrateur. Les secrets ne doivent jamais être committés.

Les autorisations sont vérifiées côté serveur. L’administrateur gère les utilisateurs, le personnel et le pointage, sans accès médical. La secrétaire peut gérer les patients et rendez-vous et consulter les dossiers en lecture seule. Le médecin consulte son agenda et peut créer ou modifier les comptes rendus de ses propres rendez-vous. L’assistant médical consulte les informations permises par son rôle.

Tout compte de démarrage nouvellement créé doit changer son mot de passe temporaire à sa première connexion. La règle de mot de passe exige 10 caractères minimum, avec majuscule, minuscule, chiffre et symbole. Le prototype académique n’est pas conçu ni autorisé pour stocker de véritables données médicales.

Les clés étrangères protègent les patients et médecins associés à des rendez-vous ; l’écran de suppression d’un patient refuse la suppression si son historique contient des rendez-vous. L’annulation ou le statut manqué libère un créneau. Les index uniques constituent une protection complémentaire contre les doublons concurrents.

## Migration locale vers les pôles — poste de Malak

Base existante : `GestionCliniqueDb`. Instance locale habituelle : `Malouka` (authentification Windows). Ne pas réinitialiser la base ni rejouer les scripts de démonstration.

Fermer l’application, ouvrir PowerShell à la racine du projet puis effectuer le diagnostic sans écriture :

```powershell
.\Database\ApplyLocalMigration.ps1 -ServerInstance "Malouka"
```

Le diagnostic vérifie le nom de la base, les tables historiques, les clés de référence et les colonnes de toute table d’extension déjà présente. Il affiche uniquement des compteurs et métadonnées. Si l’instance est nommée, utiliser exactement son nom affiché dans SSMS (ex. `Malouka\SQLEXPRESS`).

Si le diagnostic réussit, appliquer :

```powershell
.\Database\ApplyLocalMigration.ps1 -ServerInstance "Malouka" -Apply
```

Le lanceur réalise d’abord une sauvegarde serveur `COPY_ONLY, CHECKSUM` et la vérifie avec `RESTORE VERIFYONLY`. Il conserve le fichier .bak localement, puis exécute la migration SQL transactionnelle. Si la sauvegarde échoue, il n'exécute pas la migration. Si le chemin de sauvegarde par défaut est indisponible, fournir un dossier existant et accessible au compte de service SQL Server : `-BackupDirectory "C:\SQLBackups"`. Aucun .bak, aucune donnée de patient ni mot de passe ne doivent être ajoutés à Git.

En cas de politique d'exécution PowerShell restrictive, utiliser un processus local autorisé ; ne pas modifier la politique globale de la machine. Le script nécessite Windows PowerShell 5.1 et l'accès SQL Windows, sans installation obligatoire de sqlcmd.

Alternative SSMS (sauvegarde manuelle vérifiée au préalable) : sélectionner explicitement `GestionCliniqueDb` dans la liste des bases, exécuter `Migrations/20261224_Preflight_Local.sql`, puis `Migrations/20261224_PolesAndOperations.sql`. Alternative sqlcmd :

```powershell
sqlcmd -S Malouka -E -d GestionCliniqueDb -b -f 65001 -i Database/Migrations/20261224_Preflight_Local.sql
sqlcmd -S Malouka -E -d GestionCliniqueDb -b -f 65001 -i Database/Migrations/20261224_PolesAndOperations.sql
```

La migration crée 17 tables supplémentaires, conserve les données historiques et le portail/tâches locaux, vérifie les rattachements des 23 rôles et peut être rejouée. Une table incompatible ou un conflit de rattachement provoque un arrêt au lieu d'une modification destructive. Les rôles Identity manquants sont initialisés par l'application au lancement.

Vérifier ensuite la connexion locale du projet :

```powershell
dotnet user-secrets set "ConnectionStrings:ClinicDatabase" "Server=Malouka;Database=GestionCliniqueDb;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
dotnet run
```

Ne configurer cette chaîne que sur le poste local, en remplaçant le nom d'instance par celui vérifié. La configuration Git reste inchangée. Voir docs/Refonte_Poles.md pour l'intégration de la copie locale non publiée. La migration ne fusionne pas automatiquement les changements de code du portail patient.
