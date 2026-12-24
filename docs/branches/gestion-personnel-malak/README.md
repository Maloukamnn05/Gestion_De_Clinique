# Gestion du personnel et rattachement organisationnel

[← Documentation générale](../../../README.md) · [Branche `gestion-personnel-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/gestion-personnel-malak) · [Issue #3](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/3)

| Élément | Détail |
|---|---|
| Responsable | Malak Manni |
| Branche | `gestion-personnel-malak` |
| Cible de PR | `develop` |
| Jalon de code documenté | `e532363d` (avant les commits documentaires) |
| État | Extension des rôles RH publiée; recette sur les profils de l’instance locale à faire. |

## Objectif et périmètre

Gérer fiches, spécialités, contrats et dates d’entrée selon les droits RH.

## Fichiers réellement présents dans ce jalon

- [`Controllers/PersonnelController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/gestion-personnel-malak/Controllers/PersonnelController.cs)
- [`Models/StaffProfile.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/gestion-personnel-malak/Models/StaffProfile.cs)
- [`Views/Personnel/Index.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/gestion-personnel-malak/Views/Personnel/Index.cshtml)
- [`Views/Personnel/Edit.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/gestion-personnel-malak/Views/Personnel/Edit.cshtml)

## Manipulations et critères de recette

- [ ] Créer et modifier une fiche de test
- [ ] Vérifier recherche et affichage du pôle
- [ ] Tester accès RH autorisé et refus pour les autres rôles
- [ ] Vérifier la liaison du médecin à son compte

## Développement et validation

```powershell
git fetch origin
git switch gestion-personnel-malak
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #3](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/3) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Extension des rôles RH publiée; recette sur les profils de l’instance locale à faire.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
