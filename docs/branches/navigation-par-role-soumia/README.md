# Navigation par pôle et contrôle des autorisations

[← Documentation générale](../../../README.md) · [Branche `navigation-par-role-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/navigation-par-role-soumia) · [Issue #10](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/10)

| Élément | Détail |
|---|---|
| Responsable | Soumia Elorf |
| Branche | `navigation-par-role-soumia` |
| Cible de PR | `develop` |
| Jalon de code documenté | `91c8bb08` (avant les commits documentaires) |
| État | Navigation filtrée disponible dans ce jalon; recette complète de chaque rôle à faire. |

## Objectif et périmètre

Présenter uniquement les modules autorisés, sans considérer l’interface comme une protection.

## Fichiers réellement présents dans ce jalon

- [`Views/Shared/_NavigationLinks.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/navigation-par-role-soumia/Views/Shared/_NavigationLinks.cshtml)
- [`Data/ClinicRoles.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/navigation-par-role-soumia/Data/ClinicRoles.cs)
- [`Data/OperationCatalog.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/navigation-par-role-soumia/Data/OperationCatalog.cs)
- [`Controllers/PolesController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/navigation-par-role-soumia/Controllers/PolesController.cs)
- [`Controllers/OperationsController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/navigation-par-role-soumia/Controllers/OperationsController.cs)

## Manipulations et critères de recette

- [ ] Vérifier les menus visibles pour les 23 rôles
- [ ] Tester accès direct URL et POST pour un module interdit
- [ ] Vérifier pôle attribué et accès personnalisé
- [ ] Vérifier le comportement mobile et l’état actif des liens

## Développement et validation

```powershell
git fetch origin
git switch navigation-par-role-soumia
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #10](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/10) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Navigation filtrée disponible dans ce jalon; recette complète de chaque rôle à faire.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
