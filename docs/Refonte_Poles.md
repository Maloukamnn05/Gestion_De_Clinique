# Clinique EMSI — refonte fonctionnelle en six profils

> Mise à jour du 27/12/2026 : seuls les six profils internes ci-dessous sont autorisés. Les anciennes branches restent des jalons historiques.
## Périmètre
Branche d'intégration séparée, basée sur le commit distant ff80ffdaaf60c32ad562f600806dbf14ab4967b6 de sprint-mvp-malak. La copie locale du 21 décembre (rapport du projet) comporte des modifications non publiées : portail Patient, tâches par service, maquettes plus récentes éventuelles. Elles ne figurent pas dans ce commit : fusionner cette branche dans une copie de travail sauvegardée, résoudre les conflits avant livraison, et conserver les données historiques locales. Aucun compte ou écran de connexion patient ne doit être réintroduit.
Le thème existant est conservé, avec une grille de cinq services (site.css, theme.css, _Layout.cshtml.css). Les nouveaux écrans Razor réemploient les classes, la navigation et les composants existants. Aucun mot de passe ni fichier de configuration secret n'a été ajouté.

## Architecture
ASP.NET Core MVC .NET 10 / EF Core / SQL Server / Identity. Les contrôleurs et vues métier existants sont conservés. Les nouveaux modèles typés (Models/Operations.cs, ClinicPayment et ClinicNotification) ont leurs propres tables et clés étrangères. OperationCatalog centralise les champs, états, rôles de lecture et d'écriture. OperationsController exécute la liste paginée, consultation, création et mise à jour; l'archivage est représenté par les états de chaque module (pas de suppression physique de l'historique). Le serveur valide l'accès à chaque requête, les références, les montants et les conflits de créneaux. RowVersion protège des écrasements concurrents. Les paiements sont enregistrés dans un historique distinct et mettent à jour le montant réglé de la facture.
PolesController / ClinicPoles structurent six fonctions en cinq services (administration et accueil : administrateur et secrétaire d’accueil; direction : directeur général; médecine : médecin; soins : infirmière; finances : comptable). ClinicPoles et ClinicPoleRoles matérialisent le catalogue dans SQL Server. Les rôles sont maintenus par IdentityInitializer (sans créer de nouveaux identifiants ou mots de passe arbitraires). Le choix pôle → rôle → identifiants reprend la mise en page de l'ancienne connexion sans modifier le mécanisme Identity ni le changement de mot de passe obligatoire. Le pôle de l'utilisateur est déterminé par ses rôles réels côté serveur.
## Modules
| Module | Fonctionnalité | Accès principal |
|---|---|---|
| Personnel | Fiches, contrats, affectation et pointage | Administrateur |
| Pôles | Catalogue et descriptions | Administration/direction, propre pôle pour les autres |
| Rendez-vous | Agenda et réservation | Secrétariat, médecins, soins |
| Consultations | Comptes rendus liés à un rendez-vous | Médecins |
| Dossiers médicaux | Historique et consultations | Médecins et infirmière; pas le secrétariat |
| Prescriptions | Médicament et instructions saisies par le prescripteur | Médecins; lecture infirmière |
| Hospitalisations | Admission, affectation, sortie | Médecins/soins/accueil |
| Chambres et lits | Inventaire individuel, disponibilité et occupation | Infirmière (gestion), accueil (lecture) |
| Urgences | Suivi du triage documenté par le personnel | Médecins/soins |
| Laboratoire | Demande, prélèvement, résultat | Médecins/soins |
| Radiologie | Examen, planification, compte rendu | Médecins/soins |
| Pharmacie | Quantité, lot, péremption, seuil | Infirmière (stock), médecin (lecture) |
| Bloc opératoire | Intervention, salle, dates, équipe médicale | Médecins/soins |
| Équipements | Inventaire et maintenance | Administrateur |
| Fournisseurs | Commandes, quantités, livraison | Comptable |
| Facturation | Factures, enregistrement et historique des paiements | Comptable |
| Assurances | Demandes, facture liée, remboursement | Comptable |
| Plannings | Horaires, gardes, permanences et congés | Administrateur; personnel en consultation de son planning |
| Notifications | Cloche + non lues, historique, marquer comme lu | Tous, données personnelles uniquement |
| Statistiques | Indicateurs agrégés, propres modules, direction | Tous selon autorisations |
| Administration | Comptes, activation, gestion des rôles existante | Administrateur |
Tous les comptes authentifiés disposent de Mon profil, Mes notifications, sécurité et coordonnées. Les médecins voient les nouveaux records patients associés à leur agenda; les patients restent des dossiers métier sans accès à la plateforme. Le prototype est destiné à des données fictives; les droits cliniques sont à faire valider avant utilisation opérationnelle. Les nouveaux écrans constituent une base académique, non un SI médical homologué.

## Intégration sur le poste de Malak
1. Sauvegarder la copie locale et la base GestionCliniqueDb (aucune restauration ou suppression automatique).
2. Depuis la copie du projet : git fetch origin puis examiner la branche refonte-poles-malak. Fusionner ou cherry-pick le commit d'intégration **dans une branche de travail**, pas directement sur master. Préserver les tâches et données locales, sans restaurer le rôle de connexion patient.
3. Vérifier les modèles/colonnes existants dans SSMS. Les nouveaux schémas sont préfixés Pole et les scripts sont additifs. Le contrôle local vérifie la base et son contrat de schéma avant toute écriture. Exécuter les scripts initiaux manquants selon Database/README.md.
4. Sur l'instance Windows Malouka (adapter si différente) :
   `.\Database\ApplyLocalMigration.ps1 -ServerInstance "Malouka"` (diagnostic sans écriture)

   `.\Database\ApplyLocalMigration.ps1 -ServerInstance "Malouka" -Apply` (sauvegarde vérifiée puis migration).
5. Vérifier DatabaseMigrations et les tables ClinicPoles, ClinicPoleRoles, ClinicNotifications et Pole*. Relancer l'application pour initialiser les rôles manquants. Utiliser les comptes déjà enregistrés.
6. `dotnet restore`, `dotnet build -c Release`, `dotnet run`.
7. Exécuter les scénarios de recette. Vérifier la compilation du nouveau commit par GitHub Actions. La machine cloud n'a pas accès à l'instance SQL Server Windows : exécuter le lanceur sur le PC local pour appliquer la migration réelle.

## Limites du prototype
Le catalogue de pôles est fixe (l'administrateur peut modifier les descriptions). Les résultats d'examen et prescriptions sont des champs saisis et ne réalisent pas de décision médicale automatisée. Pas d'intégration laboratoire/imagerie externe, dispensation automatisée ou comptabilité réglementaire. Pas d'effacement d'historique. La validation en conditions réelles nécessite compilation, migration de test puis recette des rôles.

## Répartition des commits et branches associées
Le travail est publié sous forme de commits cumulatifs, sans force-push. Les branches base-donnees-malak, authentification-malak, gestion-comptes-malak, gestion-personnel-malak, pointage-malak, modules-metier-malak, patients-rendez-vous-soumia, dossiers-medicaux-soumia, experience-utilisateurs-malak, navigation-par-role-soumia, interface-soumia, tableau-bord-notifications-soumia et documentation-soumia pointent vers leur jalon fonctionnel. Les branches sprint-mvp-malak et refonte-poles-malak constituent la version intégrée à recetter. master et develop ne sont pas modifiés.
