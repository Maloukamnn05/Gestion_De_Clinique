# Préparation de la livraison stable

[← Documentation générale](../../../README.md) · [Branche `master`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/master) · [Issue #17](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/17)

| Élément | Détail |
|---|---|
| Responsable | Malak Manni & Soumia Elorf |
| Branche | `master` |
| Cible de PR | Branche stable finale, cible des PR |
| Jalon de code documenté | `3198e24b` (avant les commits documentaires) |
| État | Branche stable historique, mise à jour documentaire uniquement; PR develop → master à conserver en brouillon avant recette. |

## Objectif et périmètre

Protéger la branche stable jusqu’à la validation complète de develop.

## Fichiers réellement présents dans ce jalon

- [`README.md`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/master/README.md)
- [`Gestion_De_Clinique.csproj`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/master/Gestion_De_Clinique.csproj)
- [`Gestion_De_Clinique.slnx`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/master/Gestion_De_Clinique.slnx)

## Manipulations et critères de recette

- [ ] Confirmer l’intégration de develop et la recette locale
- [ ] Vérifier la documentation et les livrables EMSI
- [ ] Vérifier qu’aucun secret ou dossier patient réel ne figure dans Git
- [ ] Promouvoir la version stable seulement après approbation de l’équipe

## Développement et validation

```powershell
git fetch origin
git switch master
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #17](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/17) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas promouvoir une version non recettée.

## Limites et état réel

Branche stable historique, mise à jour documentaire uniquement; PR develop → master à conserver en brouillon avant recette.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
