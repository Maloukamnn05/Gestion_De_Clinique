# Profil personnel et expérience de tous les utilisateurs

[← Documentation générale](../../../README.md) · [Branche `experience-utilisateurs-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/experience-utilisateurs-malak) · [Issue #9](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/9)

| Élément | Détail |
|---|---|
| Responsable | Malak Manni |
| Branche | `experience-utilisateurs-malak` |
| Cible de PR | `develop` |
| Jalon de code documenté | `91c8bb08` (avant les commits documentaires) |
| État | Profil et menu disponibles; recette sur les différents comptes restante. |

## Objectif et périmètre

Créer les rubriques personnelles, conserver le design et sécuriser les modifications.

## Fichiers réellement présents dans ce jalon

- [`Controllers/ProfileController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/experience-utilisateurs-malak/Controllers/ProfileController.cs)
- [`ViewModels/ProfileViewModel.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/experience-utilisateurs-malak/ViewModels/ProfileViewModel.cs)
- [`Views/Profile/Index.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/experience-utilisateurs-malak/Views/Profile/Index.cshtml)
- [`Views/Shared/_Layout.cshtml`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/experience-utilisateurs-malak/Views/Shared/_Layout.cshtml)
- [`Controllers/NotificationsController.cs`](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/experience-utilisateurs-malak/Controllers/NotificationsController.cs)

## Manipulations et critères de recette

- [ ] Tester le menu profil et les coordonnées de chaque rôle
- [ ] Vérifier qu’un utilisateur ne peut pas modifier son rôle ou son pôle
- [ ] Tester le changement de mot de passe et les notifications
- [ ] Contrôler la session après mise à jour du téléphone

## Développement et validation

```powershell
git fetch origin
git switch experience-utilisateurs-malak
git status
dotnet restore
dotnet build -c Release
```

Les commandes de changement de branche supposent une copie de travail sauvegardée ou propre. Ne pas écraser les modifications locales. Les jalons fonctionnels peuvent précéder les correctifs SQL et les tests finaux : pour le lancement complet et la migration Windows, utiliser la branche [`sprint-mvp-malak`](https://github.com/Maloukamnn05/Gestion_De_Clinique/tree/sprint-mvp-malak) et le [guide Database](https://github.com/Maloukamnn05/Gestion_De_Clinique/blob/sprint-mvp-malak/Database/README.md). Utiliser une base de test et des données fictives ; conserver les résultats réels de chaque scénario.

## Critères de revue de la PR

- Lire le diff et contrôler les droits d'accès, les validations et les régressions relevant de cette branche.
- Rattacher les observations à [l'issue #9](https://github.com/Maloukamnn05/Gestion_De_Clinique/issues/9) ; ne cocher que les tâches testées.
- Valider la compilation et la recette pertinente avant une fusion. Documenter toute dépendance avec les branches cumulatives.
- Ne pas fusionner plusieurs PR redondantes sans revoir les commits communs.

## Limites et état réel

Profil et menu disponibles; recette sur les différents comptes restante.

La compilation et la migration SQL isolée ont réussi sur le candidat intégré précédent `8943d77`. Cela ne prouve pas que la base Windows, le portail local ou chaque écran ont été testés. Les vérifications restantes sont suivies dans l'issue dédiée.
