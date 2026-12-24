# Suivi des sprints — Gestion de clinique EMSI

**Référence :** cahier des charges version 1.1

**Équipe :** Manni Malak et Elorf Soumia, classe 4IIR-19

**Période :** du 3 au 31 décembre 2026
**Mis à jour :** 14 décembre 2026

Les dates et charges ci-dessous reprennent le cahier des charges. L’état distingue ce qui existe dans le code, ce qui a été vérifié et ce qui reste à faire avec les deux comptes de démonstration. Une compilation réussie ne remplace pas une revue manuelle des parcours de rôle.

## Sprint 1 — Cadrage, 3–9 décembre

**Charge prévue :** 4 jours × 2 h = 8 h par personne.

- **Malak :** inventaire du socle, entités candidates, périmètre et critères d’acceptation.
- **Soumia :** parcours utilisateurs, besoins d’interface, exigences et revue de cohérence.
- **Résultat :** cahier des charges version 1.1, périmètre MVP, risques et rôles établis.
- **État :** terminé ; référence conservée dans `Cahier_des_charges_Gestion_de_Clinique.docx`.

## Sprint 2 — Conception et socle, 10–16 décembre

**Charge prévue :** 5 jours × 4 h = 20 h par personne.

- **Malak :** schéma SQL versionné, EF Core, tables patient/médecin/rendez-vous/consultation, Identity, rôles et protections de données.
- **Soumia :** écran de connexion/déconnexion, navigation par rôle, layout responsive et cohérence des formulaires.
- **Résultat attendu :** base reproductible et authentification avec rôles configurés.
- **État au 14/12 :** scripts de schéma et migration versionnés, historique `DatabaseMigrations`, connexion par rôle, changement initial de mot de passe ; compilation à 0 avertissement/0 erreur. Revue visuelle et essai avec chaque compte à effectuer lors de la revue d’équipe.

## Sprint 3 — Cœur métier, 17–23 décembre

**Charge prévue :** 5 jours × 4 h = 20 h par personne.

- **Malak :** CRUD patient/médecin, recherche, persistance et vérification des droits côté serveur.
- **Soumia :** rendez-vous et consultations, dossier patient en lecture pour secrétaire, saisie clinique médecin et vérification des refus d’accès.
- **Résultat attendu :** parcours patient → rendez-vous → consultation avec jeu fictif cohérent.
- **Avancement anticipé au 14/12 :** les parcours existent ; ajout de la suppression patient confirmée/protégée par son historique, validation des rendez-vous, filtres de date/statut, restriction d’écriture aux rendez-vous du médecin connecté, et données de démonstration opt-in. Les tests de parcours avec chaque profil restent la revue d’équipe prévue au sprint.

## Sprint 4 — Stabilisation et documentation, 24–30 décembre

**Charge prévue :** 5 jours × 4 h = 20 h par personne.

- **Malak :** vérifier comptes/rôles, autorisations, scripts et environnement de démarrage ; corriger les défauts bloquants.
- **Soumia :** revue des parcours, messages et affichages ; guide d’utilisation et démonstration.
- **Résultat attendu :** version candidate documentée et relue par les deux membres.
- **État au 14/12 :** à réaliser après la revue croisée et les essais de rôle ; le jeu de données, les procédures SQL et la matrice de validation sont préparés.

## Livraison — 31 décembre

**Charge prévue :** 1 jour × 4 h = 4 h par personne.

Gel de version, compilation propre, vérification des scripts et des scénarios essentiels, démonstration des rôles et archivage des livrables. La remise finale ne doit être déclarée terminée qu’après cette vérification commune.

## Priorités de la revue d’équipe

1. Créer les comptes locaux avec User Secrets et vérifier la première connexion/changement de mot de passe pour chaque rôle.
2. Tester les droits négatifs : administrateur hors dossiers médicaux, secrétaire incapable de modifier une consultation, médecin incapable d’écrire sur le rendez-vous d’un autre médecin, assistant sans actions d’écriture.
3. Parcourir le scénario de démonstration avec données uniquement fictives : rechercher patient, planifier rendez-vous, saisir un compte rendu et consulter l’historique.
4. Tester les cas de bord : date de naissance future, rendez-vous passé, créneau occupé, référence inactive/inexistante, suppression d’un patient avec historique, doublon de pointage.
5. Valider l’affichage mobile, les états vides, les messages en français, puis pousser la version relue dans une pull request vers `develop`.

**Charge globale prévue :** 72 h par personne, 144 h pour l’équipe.
