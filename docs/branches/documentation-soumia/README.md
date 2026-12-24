# Documentation technique, UML et dossier de validation

[← Documentation générale](../../../README.md) · [Branche `documentation-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/documentation-soumia) · [Issue #13](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/13)

| Élément | Détail |
|---|---|
| Responsable | Soumia Elorf |
| Branche | `documentation-soumia` |
| Cible de PR | `develop` |
| Jalon de code documenté | `8943d77a` (avant les commits documentaires) |
| État | Documentation de refonte et de migration présente; actualisation du dossier UML à confirmer. |

## Objectif et périmètre

Aligner la documentation sur l’architecture MVC, les modules, les migrations et le statut réel.

## Fichiers réellement présents dans ce jalon

- [`README.md`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/documentation-soumia/README.md)
- [`Database/README.md`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/documentation-soumia/Database/README.md)
- [`docs/Refonte_Poles.md`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/documentation-soumia/docs/Refonte_Poles.md)
- [`docs/Validation/Recette_Poles.md`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/documentation-soumia/docs/Validation/Recette_Poles.md)
- [`docs/UML/README.md`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/documentation-soumia/docs/UML/README.md)

## Manipulations et critères de recette

- [ ] Actualiser l’organigramme en pôles et le catalogue de rôles
- [ ] Mettre à jour les diagrammes UML et la description des tables
- [ ] Documenter installation, migration locale et scénarios de recette
- [ ] Vérifier les liens et distinguer résultats vérifiés et tâches non exécutées

## Développement et validation

```powershell
git fetch origin
git switch documentation-soumia
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #13](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/13) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Documentation de refonte et de migration présente; actualisation du dossier UML à confirmer.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
