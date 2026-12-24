# Version intégrée du MVP et recette de bout en bout

[← Documentation générale](../../../README.md) · [Branche `sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) · [Issue #16](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/16)

| Élément | Détail |
|---|---|
| Responsable | Malak Manni |
| Branche | `sprint-mvp-malak` |
| Cible de PR | `develop` |
| Jalon de code documenté | `8943d77a` (avant les commits documentaires) |
| État | Compilation Release et test SQL rejoué réussis sur le commit de code 8943d77; recette Windows réelle restante. |

## Objectif et périmètre

Consolider les 21 modules, les pôles et rôles, et préparer la version de démonstration.

## Fichiers réellement présents dans ce jalon

- [`docs/Refonte_Poles.md`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/docs/Refonte_Poles.md)
- [`docs/Validation/Recette_Poles.md`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/docs/Validation/Recette_Poles.md)
- [`Database/ApplyLocalMigration.ps1`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/ApplyLocalMigration.ps1)
- [`tests/check_poles.py`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/tests/check_poles.py)
- [`.github/workflows/refonte-poles-check.yml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/.github/workflows/refonte-poles-check.yml)
- [`.github/workflows/local-migration-check.yml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/.github/workflows/local-migration-check.yml)

## Manipulations et critères de recette

- [ ] Récupérer les modifications locales non publiées sans écraser le portail patient
- [ ] Appliquer la migration après sauvegarde sur la base locale
- [ ] Recetter les 21 modules, les profils et les interfaces
- [ ] Confirmer compilation, tests SQL et cohérence avant la remise

## Développement et validation

```powershell
git fetch origin
git switch sprint-mvp-malak
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #16](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/16) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Compilation Release et test SQL rejoué réussis sur le commit de code 8943d77; recette Windows réelle restante.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
