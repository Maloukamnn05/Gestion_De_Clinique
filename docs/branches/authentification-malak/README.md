# Connexion et sélection pôle → rôle → identifiants

[← Documentation générale](../../../README.md) · [Branche `authentification-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/authentification-malak) · [Issue #2](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/2)

| Élément | Détail |
|---|---|
| Responsable | Malak Manni |
| Branche | `authentification-malak` |
| Cible de PR | `develop` |
| Jalon de code documenté | `2efef171` (avant les commits documentaires) |
| État | Catalogue de rôles et sélection intégrés au code; recette des profils sur installation locale restante. |

## Objectif et périmètre

Conserver Identity, le design et le changement de mot de passe obligatoire.

## Fichiers réellement présents dans ce jalon

- [`Controllers/AccountController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/authentification-malak/Controllers/AccountController.cs)
- [`ViewModels/LoginViewModel.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/authentification-malak/ViewModels/LoginViewModel.cs)
- [`Views/Account/Login.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/authentification-malak/Views/Account/Login.cshtml)
- [`Data/ClinicRoles.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/authentification-malak/Data/ClinicRoles.cs)
- [`Program.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/authentification-malak/Program.cs)

## Manipulations et critères de recette

- [ ] Tester le parcours des 7 pôles et de leurs rôles
- [ ] Refuser un couple pôle/rôle falsifié ou un rôle non attribué au compte
- [ ] Tester mot de passe temporaire, verrouillage et déconnexion
- [ ] Vérifier la cohérence avec les maquettes d’origine

## Développement et validation

```powershell
git fetch origin
git switch authentification-malak
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #2](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/2) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Catalogue de rôles et sélection intégrés au code; recette des profils sur installation locale restante.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
