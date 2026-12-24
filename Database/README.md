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

## Extension par pôles (branche d'intégration)

Après les scripts initiaux, appliquer la migration additive sur une **copie de test sauvegardée** avant de démarrer cette branche :

```powershell
sqlcmd -S Malouka -E -b -f 65001 -i Database/Migrations/20261224_PolesAndOperations.sql
```

Adapter le nom de serveur à l'instance SQL réellement configurée. Ce script ne supprime ni ne renomme les tables existantes ; il crée les tables Pole*, les paiements, ClinicPoles, ClinicPoleRoles et ClinicNotifications dans une transaction. Le catalogue de 23 fonctions est initialisé par Identity au lancement. Aucun mot de passe de démonstration n'est ajouté par la migration. Consulter docs/Refonte_Poles.md pour l'intégration avec les changements locaux non publiés.
