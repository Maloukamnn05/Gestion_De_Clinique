# Dossier des modèles UML — Gestion de clinique

**Projet :** Gestion de clinique — Clinique EMSI  
**Équipe :** Manni Malak et Elorf Soumia  
**Classe :** 4IIR-19  
**Date de préparation :** 14 décembre 2026

Le logo EMSI complet fourni par l’équipe apparaît sur la couverture et dans l’en-tête de chaque page PDF. Le dossier reprend la palette de l’application : bleu nuit, turquoise, blanc et gris clair. Chaque diagramme est accompagné d’un paragraphe explicatif.

## Contenu du dépôt

| Fichier | Modèle | Portée |
|---|---|---|
| `01-cas-utilisation.puml` | Cas d’utilisation | Montre les fonctions accessibles à chaque profil et les actions réservées à l’administration, au secrétariat, au médecin ou à l’assistant médical. |
| `02-classes-metier.puml` | Classes UML | Décrit les données manipulées par l’application et les liens entre patient, médecin, rendez-vous, consultation, personnel, compte et pointage. |
| `03-modele-relationnel.puml` | Modèle relationnel | Présente les tables SQL, clés primaires et étrangères, liens Identity et contraintes principales de la base. |
| `04-composants.puml` | Composants | Explique le chemin d’une requête entre le navigateur, les vues MVC, les contrôleurs, Identity, EF Core et SQL Server. |
| `05-deploiement.puml` | Déploiement | Situe le navigateur, l’application ASP.NET Core et SQL Server dans l’installation locale prévue par le projet. |
| `06-activite-rendez-vous.puml` | Activité | Détaille les étapes de création d’un rendez-vous et les décisions prises si le formulaire est invalide ou si le créneau est occupé. |
| `07-sequence-authentification.puml` | Séquence | Suit la connexion depuis le choix du rôle jusqu’au tableau de bord, y compris le contrôle du rôle et le premier changement de mot de passe. |
| `08-sequence-rendez-vous-consultation.puml` | Séquence | Suit la planification, l’affichage de l’agenda, la saisie du compte rendu et l’ouverture du dossier patient. |
| `09-sequence-pointage.puml` | Séquence | Montre comment l’administrateur enregistre une présence et comment le système contrôle le profil, les données et l’unicité du pointage. |
| `Explications_detaillees.md` | Guide de lecture | Explique les acteurs, classes, associations, contraintes et scénarios de chaque diagramme. |
| `generate_dossier.py` | Générateur PDF | Recompose le PDF à partir des SVG, avec la palette de l’application, le logo EMSI et les explications. |
| `Dossier_UML_Gestion_De_Clinique.pdf` | Document de remise | Page de garde et neuf diagrammes, un diagramme par page |
| `Dossier_UML_Gestion_De_Clinique.zip` | Archive de remise | PDF, sources PlantUML et rendus SVG |

Les diagrammes décrivent le code disponible à la date indiquée. Ils ne représentent pas des fonctionnalités non présentes (par exemple, portail patient ou facturation). Le modèle relationnel abstrait les tables standard d’ASP.NET Core Identity et détaille les tables propres à l’application.

## Ouvrir et exporter

Les fichiers `.puml` sont les sources éditables des diagrammes. Ouvrir un fichier avec PlantUML (extension Visual Studio Code ou IntelliJ) et choisir **Export Current Diagram** pour produire SVG ou PNG. Après mise à jour des rendus SVG, `generate_dossier.py` régénère le PDF (dépendances Python `reportlab` et `svglib`). Les sources restent disponibles pour les corrections.

## Notes de modélisation

- Le compte et le rôle sélectionné sont contrôlés lors de la connexion ; un succès d’authentification seul ne suffit pas si le profil sélectionné ne correspond pas au rôle du compte.
- La secrétaire crée et modifie les patients et rendez-vous. Le médecin peut saisir un compte rendu pour un rendez-vous et consulter les dossiers. L’assistant médical consulte les données permises par ses autorisations.
- Seul l’administrateur accède à la gestion des comptes, du personnel et du pointage. Il n’accède pas aux dossiers médicaux.
- Une consultation est associée à au plus un rendez-vous, et un rendez-vous a au plus une consultation. Un profil de personnel est lié à un compte et peut référencer un profil médecin.
- Les données médicales destinées à la démonstration doivent rester fictives, conformément au README du projet.

## Dépôt Git

Ce dossier est versionné dans le dépôt du projet. Ne pas ajouter de données personnelles de patients, mots de passe ou secrets de connexion aux sources UML.
