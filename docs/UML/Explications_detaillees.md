# Explications détaillées des diagrammes UML

**Projet :** Gestion de clinique — Clinique EMSI  
**Équipe :** Manni Malak et Elorf Soumia  
**Classe :** 4IIR-19  
**Date :** 14 décembre 2026

Ce document accompagne le [dossier UML](Dossier_UML_Gestion_De_Clinique.pdf). Les diagrammes modélisent le comportement et la structure présents dans le code et les scripts SQL du projet. Ils ne décrivent pas un portail pour les patients ni des modules absents comme la facturation.

## 1. Cas d’utilisation

Ce diagramme montre les fonctionnalités offertes au personnel authentifié et les sépare par rôle. Tous les profils passent par l’authentification et sont dirigés vers un tableau de bord adapté. Lorsqu’un compte est marqué pour un premier accès, le changement de mot de passe doit être effectué avant l’accès aux autres pages.

- **Administrateur :** gère les comptes et rôles, les fiches du personnel et le pointage. Il ne consulte pas les dossiers médicaux.
- **Secrétaire / réceptionniste :** crée et modifie les dossiers administratifs des patients, consulte l’annuaire médical, planifie et modifie les rendez-vous, et consulte les dossiers médicaux autorisés.
- **Médecin :** consulte son agenda, les patients et leurs dossiers, puis saisit ou modifie les comptes rendus de consultation.
- **Assistant médical :** consulte les patients, rendez-vous, l’annuaire et les dossiers dans les limites de ses autorisations ; il n’enregistre pas les consultations médicales.

La sélection visuelle d’un rôle sur la page de connexion ne donne aucun privilège à elle seule. Le serveur valide le mot de passe et vérifie que le compte appartient effectivement au rôle demandé. En cas de désaccord, la connexion est interrompue.

## 2. Classes métier

Le diagramme rassemble les entités C# qui portent les données métier, leurs propriétés principales et leurs multiplicités. `Patient` et `Doctor` sont les deux références principales d’un `Appointment`. Un patient peut avoir plusieurs rendez-vous et un médecin peut en recevoir plusieurs. La propriété `AdministrativeNotes` est réservée aux informations administratives et ne doit pas contenir de diagnostic.

Chaque rendez-vous possède un statut (`Planned`, `Confirmed`, `Completed`, `Cancelled` ou `Missed`) et peut donner lieu à zéro ou un `Consultation`. La consultation conserve les observations, le diagnostic et la date de création. Elle ne peut pas exister sans rendez-vous.

`ClinicUser` représente le compte ASP.NET Core Identity, tandis que `IdentityRole` représente un rôle attribué au compte. La relation entre comptes et rôles est plusieurs-à-plusieurs. Un compte peut avoir un `StaffProfile` professionnel ; un profil de médecin peut en plus référencer une entrée de `Doctor`. Le profil du personnel contient la date d’entrée, le contrat, la spécialité facultative et l’état actif. Plusieurs `AttendanceRecord` peuvent être associés à un profil, au plus un par date.

Les champs marqués facultatifs dans le code sont indiqués par `?` ou `0..1`. Les énumérations définissent les valeurs de statut reconnues par l’application.

## 3. Modèle relationnel simplifié

Cette vue représente les entités persistées en tables SQL Server. Les clés primaires (`PK`) identifient chaque ligne ; les clés étrangères (`FK`) matérialisent les associations. `Appointments.PatientId` référence `Patients.Id`, `Appointments.DoctorId` référence `Doctors.Id`, `Consultations.AppointmentId` référence `Appointments.Id` et `AttendanceRecords.StaffProfileId` référence `StaffProfiles.Id`. La table des patients comporte aussi une note administrative facultative, distincte des observations et diagnostics cliniques.

Les comptes Identity sont dans `AspNetUsers`, les rôles dans `AspNetRoles` et l’association entre les deux dans `AspNetUserRoles`. Des tables Identity supplémentaires (claims, logins, tokens) sont gérées par ASP.NET Core et ne sont pas détaillées ici afin de garder le schéma lisible.

Les contraintes représentées reflètent les scripts et la configuration EF Core : un rendez-vous actif ne partage pas le même créneau médecin avec un autre rendez-vous actif ; une consultation est unique par rendez-vous ; un profil est unique par compte ; le lien vers un médecin est unique lorsqu’il est renseigné ; et un pointage est unique par profil et par date. Les clés étrangères des rendez-vous empêchent la suppression d’un patient ou médecin référencé. La suppression d’un rendez-vous entraîne celle de sa consultation liée.

## 4. Composants

Le navigateur envoie des requêtes à l’application ASP.NET Core MVC. Les vues Razor affichent les pages et transmettent les formulaires aux contrôleurs. Les contrôleurs appliquent les règles métier et les attributs d’autorisation avant d’utiliser les services Identity ou le `ClinicDbContext`.

ASP.NET Core Identity gère les mots de passe, connexions, comptes, rôles et verrouillages. Entity Framework Core traduit les opérations sur les modèles en requêtes SQL. Le composant d’initialisation vérifie les rôles et crée les comptes de démarrage uniquement lorsqu’ils ont été configurés localement dans les User Secrets. Les contrôles d’accès sont faits côté serveur ; masquer un lien dans la navigation ne remplace pas l’autorisation du contrôleur.

## 5. Déploiement

Le diagramme distingue le poste client, l’hôte de l’application et SQL Server. Le navigateur communique avec l’application MVC ; l’application se connecte à `GestionCliniqueDb` à travers EF Core et le fournisseur SQL Server.

Le lancement fourni par le projet est local : profil HTTPS sur le port `7070` et HTTP sur `5184`. La chaîne de connexion utilise SQL Server local et l’authentification Windows par défaut. Chaque membre initialise sa base à partir des scripts et garde ses secrets de compte sur sa machine. Le PDF décrit la configuration de développement, pas une architecture de production ou un hébergement public.

## 6. Activité : planification d’un rendez-vous

Le parcours commence lorsque la secrétaire ouvre le formulaire et sélectionne un patient, un médecin, une date et une heure, ainsi qu’un motif. L’application valide les champs requis, puis vérifie que le médecin n’a pas déjà un rendez-vous au même créneau qui ne soit ni annulé ni manqué.

Lorsque les contrôles passent, un rendez-vous est sauvegardé avec le statut initial `Planned` et une confirmation est affichée. Si le formulaire est incomplet ou si le créneau est occupé, l’enregistrement n’est pas effectué et le formulaire revient avec un message d’erreur. L’index SQL unique constitue une protection complémentaire contre un doublon concurrent.

## 7. Séquence : authentification et premier accès

L’utilisateur choisit un profil, saisit son adresse électronique et son mot de passe, puis le contrôleur demande à Identity d’authentifier le compte. Une authentification réussie ne suffit pas : le contrôleur vérifie ensuite que le compte possède le rôle sélectionné. Si ce n’est pas le cas, la session est fermée et une erreur est présentée.

Quand `MustChangePassword` est vrai, l’utilisateur est envoyé au formulaire de changement du mot de passe. Après validation de l’ancien et du nouveau mot de passe, Identity met à jour l’empreinte et le compte n’est plus marqué pour un changement obligatoire. L’utilisateur est ensuite dirigé vers le tableau de bord de son rôle. Les échecs répétés peuvent déclencher le verrouillage temporaire configuré dans Identity.

## 8. Séquence : rendez-vous et compte rendu

La secrétaire soumet un rendez-vous. Le contrôleur vérifie la disponibilité puis enregistre les données avec leur statut initial. Le médecin authentifié ouvre l’agenda filtré pour son profil médecin et sélectionne le rendez-vous pertinent.

Lors de la création d’un compte rendu, le système vérifie qu’il n’en existe pas déjà un pour ce rendez-vous. Si les données sont valides, il enregistre les observations et le diagnostic, marque le rendez-vous comme `Completed`, puis redirige vers le dossier du patient. Le dossier réunit les rendez-vous associés, les médecins et les comptes rendus disponibles.

Le diagramme représente le parcours nominal et les principaux cas de refus. Les permissions restent imposées par les contrôleurs : la création ou modification d’un compte rendu est réservée au rôle médecin, tandis que la consultation du dossier est autorisée aux rôles médecin, secrétaire et assistant médical.

## 9. Séquence : pointage

Seul l’administrateur peut ouvrir les pages de pointage. Il choisit une date et un membre du personnel actif, puis saisit le statut (`Present`, `Late`, `Absent` ou `Leave`), les heures éventuelles d’arrivée et de départ et une note facultative.

Le contrôleur vérifie l’existence et l’activité du profil, valide les heures et le statut, puis s’assure qu’aucun pointage n’existe déjà pour le couple personne-date. Si aucun enregistrement n’existe et que les données sont conformes, le pointage est sauvegardé. Pour une personne déjà pointée ce jour-là, le système dirige l’administrateur vers l’écran de modification plutôt que de créer un doublon. Une contrainte unique en base protège également cette règle.

## Lecture des symboles

- `1`, `0..1`, `0..*` et `1..*` indiquent la multiplicité d’une association.
- `PK`, `FK` et `UQ` désignent respectivement une clé primaire, une clé étrangère et une contrainte unique.
- Dans les séquences, les flèches montrent l’ordre des échanges entre acteur, interface, contrôleur, Identity et base de données.
- Les cadres `alt` montrent des scénarios conditionnels, par exemple succès ou refus.
