# Revue transversale de la refonte par pôles

[← Documentation générale](../../../README.md) · [Branche `refonte-poles-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/refonte-poles-malak) · [Issue #15](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/15)

| Élément | Détail |
|---|---|
| Responsable | Malak Manni |
| Branche | `refonte-poles-malak` |
| Cible de PR | `develop` |
| Jalon de code documenté | `8943d77a` (avant les commits documentaires) |
| État | Même socle fonctionnel que la version sprint; branche de revue, pas un second déploiement. |

## Objectif et périmètre

Vérifier la cohérence de la solution intégrée : pôles, modules, sécurité et données.

## Fichiers réellement présents dans ce jalon

- [`Data/ClinicRoles.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/refonte-poles-malak/Data/ClinicRoles.cs)
- [`Data/OperationCatalog.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/refonte-poles-malak/Data/OperationCatalog.cs)
- [`Controllers/OperationsController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/refonte-poles-malak/Controllers/OperationsController.cs)
- [`Views/Shared/_NavigationLinks.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/refonte-poles-malak/Views/Shared/_NavigationLinks.cshtml)
- [`Database/Migrations/20261224_PolesAndOperations.sql`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/refonte-poles-malak/Database/Migrations/20261224_PolesAndOperations.sql)
- [`docs/Refonte_Poles.md`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/refonte-poles-malak/docs/Refonte_Poles.md)

## Manipulations et critères de recette

- [ ] Vérifier les 7 pôles et 23 rôles dans le catalogue
- [ ] Valider toutes les nouvelles tables et contraintes
- [ ] Comparer la base locale et la version intégrée avec les maquettes
- [ ] Recenser les écarts résiduels et suivre les correctifs

## Développement et validation

```powershell
git fetch origin
git switch refonte-poles-malak
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #15](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/15) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Même socle fonctionnel que la version sprint; branche de revue, pas un second déploiement.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
