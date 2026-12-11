# Conception — Ilyes

BF dont je suis responsable : BF-06 (cartographie manuelle), BF-07 (animation des pages du calepin), BF-08 (effet d'encre), BF-09 (son de crayon), BF-10 (afficher ou masquer le calepin)

## 1. Matrice CRUD de mes données

| Donnée | Persistante? | C · Créer | R · Lire | U · Modifier | D · Supprimer |
|---|---|---|---|---|---|
| Cases de la carte (CaseCarte) | Non | BF-06 · CarteQuadrillee (crée la grille de nbColonnes × nbLignes cases à l'entrée du donjon) | BF-06 · CarteQuadrillee, dans TrouverCase() et EstDansLaGrille() | BF-06 · CaseCarte, dans MarquerMur(), appelée par CarteQuadrillee.AjouterMur() | — : les cases ne sont jamais supprimées pendant le donjon; elles disparaissent avec lui |
| État du calepin (estOuvert) | Non | BF-10 · Calepin (fermé au début de la partie) | BF-07 · Calepin, dans Basculer(), qui lit estOuvert pour savoir s'il faut ouvrir ou fermer les pages | BF-10 · Calepin, dans Basculer() | — : l'état existe tant que le calepin existe; il est recréé fermé à la partie suivante |

## 2. Mes classes et leur couche

| Classe | Couche | Rôle en une phrase |
|---|---|---|
| Calepin | Présentation | Ouvre ou ferme le calepin et transmet les murs tracés par le joueur à la carte |
| CarteQuadrillee | Logique | Gère la grille de la carte et ajoute les murs et joue l'effet d'encre et joue le son de crayon |
| CaseCarte | Logique | Retient si une case de la carte a un mur |

## 3. Constats SOLID

### C1 — CarteQuadrillee · SRP · Violé
- Ce que montre le diagramme : CarteQuadrillee a nbColonnes, nbLignes, EstDansLaGrille(), AjouterMur() et TrouverCase(), mais aussi effetEncre : ParticleSystem et sonCrayon : AudioSource.
- Pourquoi c'est violé : son rôle se décrit avec trois « et » (grille, effet visuel, son). Changer le son du crayon oblige à modifier la classe qui gère la grille.
- Proposition : effetEncre et sonCrayon partent dans une nouvelle classe EffetsCarte (Présentation), avec les méthodes JouerEncre() et JouerCrayon(). CarteQuadrillee la reçoit par un champ assigné dans l'Inspector (association vers EffetsCarte) et l'appelle dans AjouterMur(). CarteQuadrillee garde la grille.
- BF touchés : BF-06, BF-08, BF-09
- Issue : #41

### C2 — CaseCarte · OCP · Violé
- Ce que montre le diagramme : CaseCarte a un seul attribut aUnMur : bool, avec MarquerMur() et AUnMur().
- Pourquoi c'est violé : ajouter un nouvel élément sur la carte (une porte, un trésor) oblige à ajouter des attributs et des méthodes dans CaseCarte, une classe qui fonctionne déjà.
- Proposition : une classe parente ElementCarte, avec des classes enfants Mur, Porte, Tresor. CaseCarte contient une liste d'ElementCarte. Un nouvel élément = une nouvelle classe enfant, sans toucher à CaseCarte.
- BF touchés : BF-06
- Issue : #42

### C3 — Calepin · DIP · Respecté
- Ce que montre le diagramme : Calepin a une association vers CarteQuadrillee et appelle AjouterMur() à travers TracerMur(); il n'a aucune méthode qui lit ou écrit PlayerPrefs ou un fichier.
- Pourquoi c'est respecté : Calepin transmet le tracé du joueur, mais ne sait pas où la carte est gardée. Si la carte devait être sauvegardée, seule une classe de la couche Données changerait.
- BF touchés : BF-06, BF-10
