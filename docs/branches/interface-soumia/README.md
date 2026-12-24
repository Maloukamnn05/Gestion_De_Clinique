# Cohérence des interfaces et des maquettes

[← Documentation générale](../../../README.md) · [Branche `interface-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/interface-soumia) · [Issue #12](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/12)

| Élément | Détail |
|---|---|
| Responsable | Soumia Elorf |
| Branche | `interface-soumia` |
| Cible de PR | `develop` |
| Jalon de code documenté | `91c8bb08` (avant les commits documentaires) |
| État | CSS d’origine conservés, vérification visuelle sur l’application réelle encore à réaliser. |

## Objectif et périmètre

Réutiliser les styles, le layout et les composants actuels pour tous les profils.

## Fichiers réellement présents dans ce jalon

- [`Views/Shared/_Layout.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/interface-soumia/Views/Shared/_Layout.cshtml)
- [`Views/Shared/_NavigationLinks.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/interface-soumia/Views/Shared/_NavigationLinks.cshtml)
- [`Views/Account/Login.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/interface-soumia/Views/Account/Login.cshtml)
- [`Views/Operations/Form.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/interface-soumia/Views/Operations/Form.cshtml)
- [`wwwroot/css/site.css`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/interface-soumia/wwwroot/css/site.css)
- [`wwwroot/css/theme.css`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/interface-soumia/wwwroot/css/theme.css)

## Manipulations et critères de recette

- [ ] Comparer chaque écran à la maquette existante
- [ ] Tester desktop et affichage mobile
- [ ] Contrôler navigation, formulaires, menu profil, cloche et validations
- [ ] Vérifier qu’aucune feuille CSS existante n’a été modifiée par la refonte

## Développement et validation

```powershell
git fetch origin
git switch interface-soumia
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #12](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/12) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

CSS d’origine conservés, vérification visuelle sur l’application réelle encore à réaliser.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
