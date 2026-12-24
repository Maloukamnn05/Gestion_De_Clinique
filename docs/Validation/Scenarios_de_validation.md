# Dossier de validation fonctionnelle

**Projet :** Gestion de clinique EMSI · **Classe :** 4IIR-19
**Équipe :** Manni Malak et Elorf Soumia · **État au :** 14 décembre 2026

Ce dossier relie les exigences fonctionnelles du cahier des charges aux parcours de l’application. Les données SQL de démonstration sont fictives et les identifiants de connexion ne sont volontairement pas inscrits ici.

## Traçabilité des besoins

| Besoin | Implémentation | Vérification prévue |
|---|---|---|
| F01 — Patients | `PatientsController`, `Patient`, vues Patients ; recherche nom/téléphone/e-mail ; note administrative ; suppression confirmée uniquement sans rendez-vous lié. | Créer, rechercher, modifier et supprimer un dossier sans historique ; vérifier que l’historique bloque la suppression. |
| F02 — Médecins | `DoctorsController`, spécialité, coordonnées et état actif. | Créer/modifier une fiche ; vérifier qu’un médecin inactif ne peut pas être affecté à un nouveau rendez-vous. |
| F03 — Rendez-vous | `AppointmentsController`, date future, liens patient/médecin, filtres date/statut, contrôle d’unicité en code et par index SQL. | Planifier, modifier et annuler ; tenter un créneau déjà occupé et une référence inexistante. |
| F04 — Consultations | `ConsultationsController`, observations, diagnostic, date de création et passage du rendez-vous à `Completed`. Écriture réservée au médecin associé au rendez-vous. | Médecin propriétaire crée/modifie ; un autre médecin reçoit un refus ; une seconde consultation est rejetée. |
| F05 — Recherche et listes | Recherche patients (nom, téléphone, e-mail), médecins (nom/spécialité), personnel/comptes ; filtrage rendez-vous par date et statut. | Rechercher avec chaque filtre et contrôler l’état vide. |
| F06 — Validation | DataAnnotations, règles d’âge et de date, vérification des références actives, unicité de créneaux et messages de formulaire. | Tester champs vides, format d’e-mail/téléphone invalide, date de naissance future et rendez-vous passé. |
| F07 — Authentification | ASP.NET Core Identity, connexion/déconnexion, rôles, verrouillage et changement obligatoire du mot de passe temporaire. | Tester mauvais mot de passe, rôle erroné, premier accès, déconnexion et accès anonyme refusé. |
| F08 — Autorisations | `[Authorize]` sur les contrôleurs et contrôles de rôle/profil médecin dans les actions d’écriture. | Tester positivement et négativement les comptes Administrateur, Secrétaire, Médecin et Assistant médical. |

## Résultats techniques exécutés

| Contrôle | Résultat au 14/12/2026 |
|---|---|
| `dotnet build Gestion_De_Clinique.csproj` dans un répertoire de sortie séparé | Réussi, 0 avertissement et 0 erreur. |
| Scripts de schéma | `InitialSchema.sql`, `IdentitySchema.sql`, `PersonnelSchema.sql` et la migration de notes exécutés dans l’ordre sur `GestionCliniqueDb`. |
| Historique SQL | 4 versions présentes dans `dbo.DatabaseMigrations`. |
| Chargement fictif | Deux exécutions de `DemoData.sql` sans doublons : 12 patients, 9 rendez-vous, 3 consultations et 5 pointages du jour. |
| Nettoyage/réinitialisation | `ClearDemoData.sql` a retiré uniquement les enregistrements marqués, puis `DemoData.sql` les a rechargés aux mêmes volumes. |
| Démarrage HTTP(S) | Application démarrée sur un port HTTPS local de test ; page de connexion 200, routes Patients et Administrateur anonymes 302 vers la connexion, profil HTTP 307 vers HTTPS. Aucun avertissement de redirection avec les deux ports configurés. |
| Confidentialité | E-mails d’exemple en `.test`, numéros factices, rendez-vous/consultations marqués `DEMO`; aucun dossier patient réel n’est versionné. |

## Revue manuelle requise avant la remise

La compilation et les contrôles SQL ne prouvent pas à eux seuls la qualité de chaque écran. Les deux membres doivent encore signer la revue croisée dans les sprints 3 et 4 : connexion avec les comptes de démonstration locaux, refus d’accès selon la matrice de rôles, affichage responsive, messages/formulaires et démonstration patient → rendez-vous → consultation.

Les comptes, mots de passe, secrets et données médicales réelles ne doivent jamais être ajoutés à ce document ou au dépôt GitHub.
