# Migration SQL locale et intégrité du schéma

[← Documentation générale](../../../README.md) · [Branche `base-donnees-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/base-donnees-malak) · [Issue #4](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/4)

| Élément | Détail |
|---|---|
| Responsable | Malak Manni |
| Branche | `base-donnees-malak` |
| Cible de PR | `develop` |
| Jalon de code documenté | `c303af4d` (avant les commits documentaires) |
| État | Tests SQL Server isolés et compilation de la version intégrée réussis; base Windows réelle non encore migrée. |

## Objectif et périmètre

Adapter la migration à GestionCliniqueDb sans écraser les données existantes.

## Fichiers réellement présents dans ce jalon

- [`Database/ApplyLocalMigration.ps1`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/base-donnees-malak/Database/ApplyLocalMigration.ps1)
- [`Database/Migrations/20261224_Preflight_Local.sql`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/base-donnees-malak/Database/Migrations/20261224_Preflight_Local.sql)
- [`Database/Migrations/20261224_PolesAndOperations.sql`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/base-donnees-malak/Database/Migrations/20261224_PolesAndOperations.sql)
- [`Data/ClinicDbContext.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/base-donnees-malak/Data/ClinicDbContext.cs)
- [`Data/OperationsMapping.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/base-donnees-malak/Data/OperationsMapping.cs)

## Manipulations et critères de recette

- [ ] Diagnostiquer l’instance Malouka et les tables historiques
- [ ] Vérifier la sauvegarde COPY_ONLY et RESTORE VERIFYONLY avant -Apply
- [ ] Exécuter la migration sur le poste de Malak et vérifier les 17 tables et la version
- [ ] Confirmer que la réexécution ne duplique ni données ni notifications

## Développement et validation

```powershell
git fetch origin
git switch base-donnees-malak
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #4](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/4) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Tests SQL Server isolés et compilation de la version intégrée réussis; base Windows réelle non encore migrée.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
