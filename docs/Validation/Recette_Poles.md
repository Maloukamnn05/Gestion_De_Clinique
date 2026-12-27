# Recette après migration sur base fictive
Les tests ci-dessous sont **à exécuter** sur une copie de la base, avec une compilation .NET validée. Ne pas utiliser de dossier médical réel.

| Test | Résultat attendu |
|---|---|
| Rejouer le script de migration deux fois | Aucune suppression, pas de doublon des pôles ou notifications d'accueil |
| Sélectionner chaque pôle sur l'écran de connexion | Seuls les rôles rattachés s'affichent; mêmes cartes que la maquette |
| Envoyer manuellement un rôle différent du compte ou un couple pôle/rôle invalide | Connexion refusée |
| Administrateur, directeur général, secrétaire d’accueil, infirmière, médecin et comptable connectés | Cloche, menu profil, page notifications, navigation filtrée |
| Profil | Téléphone modifiable; rôle/pôle et identité non modifiables depuis le profil |
| Notification d'un autre compte, POST Read avec son ID | HTTP 404. ReadAll ne concerne que le compte courant |
| Utilisateur non autorisé : URL directe Operations/Index ou Save | Accès refusé côté serveur, aucune écriture |
| Créer puis modifier un enregistrement dans chaque nouveau module | Champs et statuts cohérents, conservation de l'identifiant et création d'une notification privée |
| Deux admissions actives dans le même lit | La seconde est refusée |
| Sortie puis réutilisation du lit | Le lit redevient utilisable, historique conservé |
| Interventions ou horaires se chevauchant | Conflit refusé |
| Médecin sans dossier associé au patient | Sélection et écriture refusées |
| Pharmacie | Quantité non négative, seuil et péremption visibles |
| Facture de 100 MAD; paiement 40 puis 60 | Facture partiellement réglée puis réglée; deux écritures d'historique |
| Paiement > solde ou référence dupliquée | Refus et absence d'écriture |
| Demande assurance sur une facture d'un autre patient | Refus |
| Deux sessions modifient la même fiche | La seconde ne remplace pas la version récente |
| Ancien compte patient ou ancien rôle supprimé | Aucun profil ni possibilité de connexion; l’historique reste en base |
| Secrétaire sur MedicalRecords/Details, directeur sur Users/Create, infirmière sur Consultations/Create | Refus côté serveur |
| Comptes de rôles supprimés ou ambigus après migration | Verrouillage; aucune réactivation via les écrans actifs |
| Design | Comparer chaque écran avec sa maquette d'origine; thème conservé et cinq cartes de services |


## Validation dédiée de la migration locale

- Lancer `Database/ApplyLocalMigration.ps1` sans `-Apply` : diagnostic lecture seule.
- Avec une base SQL de test : exécuter la migration deux fois et vérifier la conservation des lignes historiques, des données et tâches locales. Le workflow `local-migration-check.yml` exécute ce scénario sur SQL Server jetable avec des lignes fictives.
- Sur le poste de Malak uniquement : après diagnostic, arrêter l'application, lancer avec `-Apply`; vérifier le fichier .bak, le résultat de RESTORE VERIFYONLY, les 17 tables, les deux marqueurs de version et les compteurs.
- N'exécuter aucune restauration automatique ni script de données démo dans la base réelle.
