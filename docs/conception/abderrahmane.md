# Conception — Abderrahmane

BF dont je suis responsable : BF-01 (déplacement case par case), BF-02 (animation de la caméra), BF-03 (effet lumineux de découverte), BF-04 (bruit de pas), BF-05 (boussole)

## 1. Matrice CRUD de mes données

| Donnée | Persistante? | C · Créer | R · Lire | U · Modifier | D · Supprimer |
|---|---|---|---|---|---|
| Case actuelle du héros (caseActuelle) | Non | BF-01 · HerosController (case de départ à l'entrée du donjon) | BF-01 · HerosController, dans CalculerCaseSuivante() | BF-01 · HerosController, dans DeplacerVers(), après Donjon.EstCaseLibre() | — : la case n'est jamais supprimée; elle est recréée à l'entrée du donjon suivant |
| Direction du héros (direction) | Non | BF-05 · HerosController (direction de départ à l'entrée du donjon) | BF-05 · Boussole, dans AfficherDirection(direction) | BF-05 · HerosController, dans Tourner(sens) | — : la direction existe tant que le héros existe; elle est recréée à la partie suivante |
| Cases découvertes du donjon | Non | BF-03 · Donjon, dans MarquerDecouverte() la première fois que le héros entre dans une case | BF-03 · Donjon, dans MarquerDecouverte(), qui renvoie vrai seulement pour une nouvelle case (c'est ce qui déclenche le halo) | — : une case découverte le reste jusqu'à la fin du donjon | — : les cases découvertes disparaissent avec le donjon; un nouveau donjon repart de zéro |
| Donjons terminés (progression) | Oui | BF proposé · GestionnaireSauvegarde (classe proposée), appelée à la fin du premier donjon | BF proposé · GestionnaireSauvegarde (classe proposée), au lancement du jeu | BF proposé · GestionnaireSauvegarde (classe proposée), à chaque donjon terminé | BF proposé · GestionnaireSauvegarde (classe proposée), bouton Nouvelle partie |

## 2. Mes classes et leur couche

| Classe | Couche | Rôle en une phrase |
|---|---|---|
| HerosController | Logique | Déplace le héros case par case et joue l'animation de la caméra et lance le halo de découverte et joue le bruit de pas |
| Donjon | Logique | Dit si une case est libre et retient les cases déjà découvertes |
| Boussole | Présentation | Affiche la direction vers laquelle le héros regarde |
| GestionnaireSauvegarde (classe proposée) | Données | Lit et écrit la progression des donjons dans PlayerPrefs |

## 3. Constats SOLID

### C1 — HerosController · SRP · Violé
- Ce que montre le diagramme : HerosController a les attributs caseActuelle et direction, mais aussi cameraAnim : Animator, halo : ParticleSystem et sonPas : AudioSource, avec les méthodes Avancer(), Tourner() et DeplacerVers().
- Pourquoi c'est violé : son rôle se décrit avec trois « et » (déplacement, effets visuels, son). Changer le son des pas ou l'effet du halo oblige à modifier la classe qui gère le déplacement.
- Proposition : halo et sonPas partent dans une nouvelle classe EffetsDeplacement (Présentation), avec les méthodes JouerPas() et AfficherHalo(). HerosController la reçoit par un champ assigné dans l'Inspector (association vers EffetsDeplacement) et l'appelle après un déplacement réussi. HerosController garde caseActuelle, direction, Avancer(), Tourner() et DeplacerVers().
- BF touchés : BF-01, BF-03, BF-04
- Issue : #39

### C2 — Boussole · OCP · Respecté
- Ce que montre le diagramme : Boussole a une seule méthode AfficherDirection(direction : Vector3) et aucun attribut de type énumération.
- Pourquoi c'est respecté : la méthode reçoit un vecteur, pas un type de direction à traiter cas par cas. Ajouter de nouvelles directions (par exemple les diagonales) ne demande pas de modifier AfficherDirection().
- BF touchés : BF-05

### C3 — Donjon · DIP · Respecté
- Ce que montre le diagramme : Donjon a EstCaseLibre() et MarquerDecouverte(), et aucune méthode qui lit ou écrit PlayerPrefs ou un fichier.
- Pourquoi c'est respecté : Donjon garde les cases découvertes seulement en mémoire, pendant la partie. Si la progression doit être sauvegardée, c'est GestionnaireSauvegarde (couche Données) qui l'écrit; la logique ne sait pas où les données sont rangées.
- BF touchés : BF-01, BF-03
