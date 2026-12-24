# Parcours patients et rendez-vous avec droits contextualisés

[← Documentation générale](../../../README.md) · [Branche `patients-rendez-vous-soumia`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/patients-rendez-vous-soumia) · [Issue #6](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/6)

| Élément | Détail |
|---|---|
| Responsable | Soumia Elorf |
| Branche | `patients-rendez-vous-soumia` |
| Cible de PR | `develop` |
| Jalon de code documenté | `2ab9b804` (avant les commits documentaires) |
| État | Modifications d’autorisation publiées; portail patient local à rapprocher avant livraison. |

## Objectif et périmètre

Préserver les écrans existants et vérifier l’accès aux rendez-vous selon le rôle.

## Fichiers réellement présents dans ce jalon

- [`Controllers/PatientsController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/patients-rendez-vous-soumia/Controllers/PatientsController.cs)
- [`Controllers/AppointmentsController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/patients-rendez-vous-soumia/Controllers/AppointmentsController.cs)
- [`Views/Patients/Index.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/patients-rendez-vous-soumia/Views/Patients/Index.cshtml)
- [`Views/Appointments/Index.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/patients-rendez-vous-soumia/Views/Appointments/Index.cshtml)

## Manipulations et critères de recette

- [ ] Vérifier recherche, création et modification avec des données fictives
- [ ] Contrôler agenda médecin, créneaux, annulation et référence patient
- [ ] Confirmer qu’un médecin ne voit que ses patients associés
- [ ] Préserver et fusionner le portail patient local non publié si présent

## Développement et validation

```powershell
git fetch origin
git switch patients-rendez-vous-soumia
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #6](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/6) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Modifications d’autorisation publiées; portail patient local à rapprocher avant livraison.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
