# Dossier des modèles UML — Gestion de clinique

**Projet :** Gestion de clinique — Clinique EMSI  
**Équipe :** Manni Malak et Elorf Soumia  
**Classe :** 4IIR-19  
**Date de préparation :** 14 décembre 2026

Le logo EMSI présent sur la couverture et dans l’en-tête des pages PDF provient de l’image de signature fournie avec le projet. Il est inclus dans `renders/logo-emsi.png` dans l’archive.

## Contenu du dépôt

| Fichier | Modèle | Portée |
|---|---|---|
| `01-cas-utilisation.puml` | Cas d’utilisation | Parcours autorisés par profil |
| `02-classes-metier.puml` | Classes UML | Entités métier, propriétés clés et associations |
| `03-modele-relationnel.puml` | Modèle relationnel | Tables métier, RH et Identity utiles au projet |
| `04-composants.puml` | Composants | MVC, Identity, accès aux données et SQL Server |
| `05-deploiement.puml` | Déploiement | Navigateur, application ASP.NET Core, base SQL Server |
| `06-activite-rendez-vous.puml` | Activité | Planification d’un rendez-vous et contrôle du créneau |
| `07-sequence-authentification.puml` | Séquence | Connexion, validation du rôle et changement initial du mot de passe |
| `08-sequence-rendez-vous-consultation.puml` | Séquence | Rendez-vous, saisie de consultation et dossier patient |
| `09-sequence-pointage.puml` | Séquence | Enregistrement du pointage par l’administrateur |
| `Dossier_UML_Gestion_De_Clinique.pdf` | Document de remise | Page de garde et neuf diagrammes, un diagramme par page |
| `Dossier_UML_Gestion_De_Clinique.zip` | Archive de remise | PDF, sources PlantUML et rendus SVG |

Les diagrammes décrivent le code disponible à la date indiquée. Ils ne représentent pas des fonctionnalités non présentes (par exemple, portail patient ou facturation). Le modèle relationnel abstrait les tables standard d’ASP.NET Core Identity et détaille les tables propres à l’application.

## Ouvrir et exporter

Les fichiers `.puml` sont les sources éditables des diagrammes. Ouvrir un fichier avec PlantUML (extension Visual Studio Code ou IntelliJ) et choisir **Export Current Diagram** pour produire SVG ou PNG. Pour remettre un PDF, exporter les diagrammes en SVG puis les assembler dans l’ordre du tableau avec l’outil demandé par l’enseignante. Les sources restent disponibles pour les corrections.

## Notes de modélisation

- Le compte et le rôle sélectionné sont contrôlés lors de la connexion ; un succès d’authentification seul ne suffit pas si le profil sélectionné ne correspond pas au rôle du compte.
- La secrétaire crée et modifie les patients et rendez-vous. Le médecin peut saisir un compte rendu pour un rendez-vous et consulter les dossiers. L’assistant médical consulte les données permises par ses autorisations.
- Seul l’administrateur accède à la gestion des comptes, du personnel et du pointage. Il n’accède pas aux dossiers médicaux.
- Une consultation est associée à au plus un rendez-vous, et un rendez-vous a au plus une consultation. Un profil de personnel est lié à un compte et peut référencer un profil médecin.
- Les données médicales destinées à la démonstration doivent rester fictives, conformément au README du projet.

## Dépôt Git

Ce dossier est versionné dans le dépôt du projet. Ne pas ajouter de données personnelles de patients, mots de passe ou secrets de connexion aux sources UML.
