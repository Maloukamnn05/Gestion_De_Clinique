# Intégration des branches fonctionnelles dans develop

[← Documentation générale](../../../README.md) · [Branche `develop`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/develop) · [Issue #14](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/14)

| Élément | Détail |
|---|---|
| Responsable | Malak Manni & Soumia Elorf |
| Branche | `develop` |
| Cible de PR | `master` |
| Jalon de code documenté | `fc578022` (avant les commits documentaires) |
| État | Branche d’intégration historique; les PR de refonte sont en revue et aucune fusion applicative n’est effectuée. |

## Objectif et périmètre

Organiser la revue croisée et fusionner seulement les changements validés.

## Fichiers réellement présents dans ce jalon

- [`.github/CODEOWNERS`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/develop/.github/CODEOWNERS)
- [`README.md`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/develop/README.md)

## Manipulations et critères de recette

- [ ] Examiner les PR dans l’ordre des dépendances et les détails des commits cumulatifs
- [ ] Éviter les fusions redondantes des PR partageant le même socle
- [ ] Lancer les contrôles de compilation et de migration après intégration
- [ ] Valider ensemble les scénarios de recette avant la promotion vers master

## Développement et validation

```powershell
git fetch origin
git switch develop
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #14](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/14) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Organiser les revues croisées et l'intégration avant la PR stable.

## Limites et état réel

Branche d’intégration historique; les PR de refonte sont en revue et aucune fusion applicative n’est effectuée.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
