# Administration des comptes et rattachement aux pôles

[← Documentation générale](../../../README.md) · [Branche `gestion-comptes-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/gestion-comptes-malak) · [Issue #1](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/1)

| Élément | Détail |
|---|---|
| Responsable | Malak Manni |
| Branche | `gestion-comptes-malak` |
| Cible de PR | `develop` |
| Jalon de code documenté | `2efef171` (avant les commits documentaires) |
| État | Formulaires et validations serveur présents; tests d’identité locaux à faire. |

## Objectif et périmètre

Créer et administrer les comptes selon le catalogue de 23 fonctions, sans accès médical implicite.

## Fichiers réellement présents dans ce jalon

- [`Controllers/UsersController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/gestion-comptes-malak/Controllers/UsersController.cs)
- [`ViewModels/UserCreateViewModel.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/gestion-comptes-malak/ViewModels/UserCreateViewModel.cs)
- [`Views/Users/Create.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/gestion-comptes-malak/Views/Users/Create.cshtml)
- [`Views/Users/Index.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/gestion-comptes-malak/Views/Users/Index.cshtml)
- [`Data/ClinicRoles.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/gestion-comptes-malak/Data/ClinicRoles.cs)

## Manipulations et critères de recette

- [ ] Créer un compte fictif et choisir un pôle puis une fonction
- [ ] Vérifier la fiche professionnelle, l’activation et la désactivation
- [ ] Refuser l’accès administrateur à un rôle non autorisé
- [ ] Confirmer le changement du mot de passe temporaire à la première connexion

## Développement et validation

```powershell
git fetch origin
git switch gestion-comptes-malak
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #1](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/1) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Formulaires et validations serveur présents; tests d’identité locaux à faire.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
