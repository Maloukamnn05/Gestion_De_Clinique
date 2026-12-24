# Pointage, présence et contrôles RH

[← Documentation générale](../../../README.md) · [Branche `pointage-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/pointage-malak) · [Issue #7](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/7)

| Élément | Détail |
|---|---|
| Responsable | Malak Manni |
| Branche | `pointage-malak` |
| Cible de PR | `develop` |
| Jalon de code documenté | `e532363d` (avant les commits documentaires) |
| État | Pointage historique conservé; vérifications fonctionnelles locales restantes. |

## Objectif et périmètre

Conserver les présences quotidiennes et adapter l’accès aux fonctions RH.

## Fichiers réellement présents dans ce jalon

- [`Controllers/AttendanceController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/pointage-malak/Controllers/AttendanceController.cs)
- [`Models/AttendanceRecord.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/pointage-malak/Models/AttendanceRecord.cs)
- [`Views/Attendance/Index.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/pointage-malak/Views/Attendance/Index.cshtml)
- [`Database/PersonnelSchema.sql`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/pointage-malak/Database/PersonnelSchema.sql)

## Manipulations et critères de recette

- [ ] Saisir un pointage fictif pour une date
- [ ] Vérifier heures, statuts et absence de doublon pour une personne/date
- [ ] Tester le refus d’accès à un rôle non RH
- [ ] Vérifier le lien entre personnel et planning dans la version intégrée

## Développement et validation

```powershell
git fetch origin
git switch pointage-malak
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #7](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/7) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Pointage historique conservé; vérifications fonctionnelles locales restantes.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
