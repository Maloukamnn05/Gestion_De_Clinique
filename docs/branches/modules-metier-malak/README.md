# 13 modules complémentaires et paiements

[← Documentation générale](../../../README.md) · [Branche `modules-metier-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/modules-metier-malak) · [Issue #5](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/5)

| Élément | Détail |
|---|---|
| Responsable | Malak Manni |
| Branche | `modules-metier-malak` |
| Cible de PR | `develop` |
| Jalon de code documenté | `35095d9b` (avant les commits documentaires) |
| État | Code des 13 modules publié; migration finale et navigation disponibles dans la branche intégrée. |

## Objectif et périmètre

Étendre la clinique par des modèles typés, des formulaires métier et des contrôles d’intégrité.

## Fichiers réellement présents dans ce jalon

- [`Controllers/OperationsController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/modules-metier-malak/Controllers/OperationsController.cs)
- [`Controllers/PaymentsController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/modules-metier-malak/Controllers/PaymentsController.cs)
- [`Data/OperationCatalog.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/modules-metier-malak/Data/OperationCatalog.cs)
- [`Data/OperationsMapping.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/modules-metier-malak/Data/OperationsMapping.cs)
- [`Models/Operations.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/modules-metier-malak/Models/Operations.cs)
- [`Views/Operations/Index.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/modules-metier-malak/Views/Operations/Index.cshtml)
- [`Views/Payments/Index.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/modules-metier-malak/Views/Payments/Index.cshtml)

## Manipulations et critères de recette

- [ ] Recetter les prescriptions, hospitalisations, lits, urgences, laboratoire et radiologie
- [ ] Recetter pharmacie, bloc opératoire, équipements, fournisseurs et plannings
- [ ] Vérifier factures, paiements et assurances; refuser dépassement du solde
- [ ] Tester conflits de lits et de créneaux, références, permissions et concurrence

## Développement et validation

```powershell
git fetch origin
git switch modules-metier-malak
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #5](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/5) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Code des 13 modules publié; migration finale et navigation disponibles dans la branche intégrée.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
