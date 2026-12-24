# Accès sécurisé aux dossiers et consultations

[← Documentation générale](../../../README.md) · [Branche `dossiers-medicaux-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/dossiers-medicaux-soumia) · [Issue #8](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/8)

| Élément | Détail |
|---|---|
| Responsable | Soumia Elorf |
| Branche | `dossiers-medicaux-soumia` |
| Cible de PR | `develop` |
| Jalon de code documenté | `2ab9b804` (avant les commits documentaires) |
| État | Règles d’accès publiées; validation clinique fictive et revue des droits restantes. |

## Objectif et périmètre

Préserver le parcours consultation et contrôler les droits côté serveur.

## Fichiers réellement présents dans ce jalon

- [`Controllers/MedicalRecordsController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/dossiers-medicaux-soumia/Controllers/MedicalRecordsController.cs)
- [`Controllers/ConsultationsController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/dossiers-medicaux-soumia/Controllers/ConsultationsController.cs)
- [`Views/MedicalRecords/Details.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/dossiers-medicaux-soumia/Views/MedicalRecords/Details.cshtml)
- [`Views/Consultations/Create.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/dossiers-medicaux-soumia/Views/Consultations/Create.cshtml)

## Manipulations et critères de recette

- [ ] Tester accès médecin à ses patients et refus d’un dossier non associé
- [ ] Vérifier qu’une consultation se rattache au bon rendez-vous
- [ ] Tester les accès de lecture des rôles concernés
- [ ] Recetter affichage des comptes rendus sans données réelles

## Développement et validation

```powershell
git fetch origin
git switch dossiers-medicaux-soumia
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #8](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/8) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Règles d’accès publiées; validation clinique fictive et revue des droits restantes.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
