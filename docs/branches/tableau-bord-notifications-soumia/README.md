# Tableaux de bord, statistiques et notifications privées

[← Documentation générale](../../../README.md) · [Branche `tableau-bord-notifications-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/tableau-bord-notifications-soumia) · [Issue #11](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/11)

| Élément | Détail |
|---|---|
| Responsable | Soumia Elorf |
| Branche | `tableau-bord-notifications-soumia` |
| Cible de PR | `develop` |
| Jalon de code documenté | `91c8bb08` (avant les commits documentaires) |
| État | Pages et filtres par utilisateur publiés; tests multi-comptes locaux à faire. |

## Objectif et périmètre

Intégrer la cloche, la page des notifications, le compteur et des indicateurs adaptés aux droits.

## Fichiers réellement présents dans ce jalon

- [`Controllers/DashboardController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/tableau-bord-notifications-soumia/Controllers/DashboardController.cs)
- [`Controllers/StatisticsController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/tableau-bord-notifications-soumia/Controllers/StatisticsController.cs)
- [`Controllers/NotificationsController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/tableau-bord-notifications-soumia/Controllers/NotificationsController.cs)
- [`ViewComponents/NotificationsViewComponent.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/tableau-bord-notifications-soumia/ViewComponents/NotificationsViewComponent.cs)
- [`Views/Notifications/Index.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/tableau-bord-notifications-soumia/Views/Notifications/Index.cshtml)
- [`Views/Statistics/Index.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/tableau-bord-notifications-soumia/Views/Statistics/Index.cshtml)

## Manipulations et critères de recette

- [ ] Tester enregistrement, compteur et lecture des notifications
- [ ] Tester marquer une notification et toutes comme lues
- [ ] Refuser lecture d’une notification d’un autre compte
- [ ] Vérifier les statistiques agrégées et les parcours de chaque rôle

## Développement et validation

```powershell
git fetch origin
git switch tableau-bord-notifications-soumia
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #11](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/11) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Pages et filtres par utilisateur publiés; tests multi-comptes locaux à faire.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
