# Registre des risques — Blorb

Échelles : P et I de 1 à 3. Criticité = P × I (1–2 faible, 3–4 moyenne, 6–9 élevée). Revu à chaque sprint planning.

## Synthèse (de la criticité la plus haute à la plus basse)

| ID | Risque | Criticité | Responsable |
|---|---|---|---|
| R1 | Déplacement du héros dans une case bloquée | 6 (élevée) | Ilyes |
| R2 | Perte des tracés du calepin | 6 (élevée) | Abderrahmane |
| R3 | Retard sur l'attaque en temps réel | 4 (moyenne) | Ozan |
| R4 | Commandes du calepin mal précisées | 4 (moyenne) | Abderrahmane |
| R5 | Intégration tardive des trois niveaux | 4 (moyenne) | Ilyes |
| R6 | Modifications Git mal coordonnées | 4 (moyenne) | Ozan |

## R1 — Déplacement du héros dans une case bloquée

- **Risque :** Parce que BF-01 prévoit des déplacements case par case avec des obstacles, il est possible que le contrôle de la case suivante soit incorrect, ce qui entraînerait le passage du héros à travers un mur et bloquerait une exploration fiable.
- **BF touchés :** BF-01
- **Catégorie :** Technique
- **P :** 2 — Le déplacement et la détection des obstacles doivent fonctionner ensemble; cette dépendance peut provoquer une erreur.
- **I :** 3 — BF-01 est Essentiel; une défaillance majeure empêcherait l'exploration normale des donjons.
- **Criticité :** 6 (élevée)
- **Stratégie :** Réduire
- **Mitigation :** Ilyes teste dans Unity un déplacement vers une case libre et un déplacement vers une case bloquée; il note les deux résultats dans l'issue R1 avant la fusion du déplacement.
- **Déclencheur :** Le héros entre dans une case qui devrait être bloquée pendant un test.
- **Contingence :** Ne pas fusionner la modification; revenir à la dernière version fonctionnelle de la branche, corriger le contrôle des cases et refaire le test.
- **Responsable :** Ilyes
- **Statut :** Ouvert

## R2 — Perte des tracés du calepin

- **Risque :** Parce que BF-06 permet de dessiner sur le calepin et BF-10 de l'ouvrir et de le fermer, il est possible que les dessins disparaissent à la réouverture, ce qui entraînerait la perte de la carte construite par le joueur.
- **BF touchés :** BF-06, BF-10
- **Catégorie :** Technique
- **P :** 2 — L'affichage et la conservation des tracés doivent rester cohérents lorsque le calepin est fermé puis rouvert.
- **I :** 3 — BF-06 et BF-10 sont Essentiels; la perte des tracés compromettrait la cartographie manuelle.
- **Criticité :** 6 (élevée)
- **Stratégie :** Réduire
- **Mitigation :** Abderrahmane dessine trois murs sur le calepin, l'ouvre et le ferme dix fois, puis vérifie que les trois tracés sont toujours présents; il écrit le résultat dans l'issue R2.
- **Déclencheur :** Au moins un tracé disparaît après fermeture et réouverture du calepin.
- **Contingence :** Ne pas fusionner la version concernée; revenir à la dernière version fonctionnelle, corriger la conservation des tracés et refaire le test.
- **Responsable :** Abderrahmane
- **Statut :** Ouvert

## R3 — Retard sur l'attaque en temps réel

- **Risque :** Parce qu'Ozan est responsable de BF-11 à BF-15 et de ses tests Unity, il est possible que l'attaque en temps réel prenne plus de temps que prévu, ce qui entraînerait un retard de un à trois jours sur le niveau 3.
- **BF touchés :** BF-11
- **Catégorie :** Humain
- **P :** 2 — Les fonctionnalités et les tests du niveau 3 sont regroupés chez un même responsable; cette charge peut entraîner un retard.
- **I :** 2 — Un retard de un à trois jours est possible sans suppression prévue du BF Essentiel.
- **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :** Avant d'intégrer le niveau 3, Ozan fait vérifier par un autre membre une attaque simple qui réduit les points de vie d'un ennemi à portée et consigne le résultat dans l'issue du registre.
- **Déclencheur :** —
- **Contingence :** —
- **Responsable :** Ozan
- **Statut :** Ouvert

## R4 — Commandes du calepin mal précisées

- **Risque :** Parce que BF-06 et BF-10 ne précisent pas la touche d'ouverture ni la méthode exacte de dessin, il est possible que les interactions du calepin soient interprétées différemment, ce qui entraînerait un à trois jours de corrections.
- **BF touchés :** BF-06, BF-10
- **Catégorie :** Exigences
- **P :** 2 — Les commandes précises ne figurent pas dans le cahier des charges présent dans le dépôt.
- **I :** 2 — Une divergence d'interprétation pourrait demander un à trois jours de correction, sans retirer ces BF.
- **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :** Abderrahmane écrit les commandes choisies pour ouvrir, fermer et dessiner dans un commentaire de l'issue du registre; Ilyes et Ozan confirment par écrit qu'ils ont compris ces commandes.
- **Déclencheur :** —
- **Contingence :** —
- **Responsable :** Abderrahmane
- **Statut :** Ouvert

## R5 — Intégration tardive des trois niveaux

- **Risque :** Parce que les trois niveaux de Blorb sont attribués à des membres différents et doivent former un seul jeu, il est possible que leur enchaînement soit testé trop tard, ce qui entraînerait un à trois jours de corrections avant la remise.
- **BF touchés :** Tout le projet
- **Catégorie :** Planification
- **P :** 2 — Trois niveaux développés séparément devront être intégrés dans un même projet Unity.
- **I :** 2 — Une intégration tardive pourrait nécessiter un à trois jours de corrections sans retirer de BF.
- **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :** Avant le début de la semaine 13, Ilyes organise un essai du passage du niveau 1 au niveau 2, puis au niveau 3, et consigne pour chacun si la transition fonctionne.
- **Déclencheur :** —
- **Contingence :** —
- **Responsable :** Ilyes
- **Statut :** Ouvert

## R6 — Modifications Git mal coordonnées

- **Risque :** Parce que trois personnes contribuent au même dépôt Unity, il est possible que des modifications de scènes ou de prefabs soient faites en parallèle sans coordination, ce qui entraînerait des conflits de fusion et un à trois jours de reprise.
- **BF touchés :** Tout le projet
- **Catégorie :** Communication
- **P :** 2 — Plusieurs membres utilisent le même dépôt et pourraient modifier les mêmes fichiers Unity.
- **I :** 2 — Un conflit peut demander un à trois jours de reprise sans suppression prévue de BF.
- **Criticité :** 4 (moyenne)
- **Stratégie :** Réduire
- **Mitigation :** Ozan publie dans l'issue du registre la règle suivante : « Une branche par tâche; annoncer les scènes modifiées et demander une revue avant chaque fusion ». Ilyes et Abderrahmane confirment l'avoir lue.
- **Déclencheur :** —
- **Contingence :** —
- **Responsable :** Ozan
- **Statut :** Ouvert
