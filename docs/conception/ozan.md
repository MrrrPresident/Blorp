# Conception — Ozan

BF dont je suis responsable : BF-11 (combat en temps réel), BF-12 (animation de frappe), BF-13 (effet d'impact), BF-14 (son d'impact), BF-15 (barre de vie du héros)

## 1. Matrice CRUD de mes données

| Donnée | Persistante? | C · Créer | R · Lire | U · Modifier | D · Supprimer |
|---|---|---|---|---|---|
| Points de vie du héros | Non | BF-11 · HerosCombat (pointsDeVie = pointsDeVieMax au début de la partie) | BF-15 · BarreDeVie, dans MettreAJour(pointsDeVie, pointsDeVieMax), appelée par HerosCombat | BF-11 · HerosCombat, dans SubirDegats() | — : les points de vie ne sont jamais supprimés; ils sont recréés pleins à la partie suivante |
| Ennemis du donjon | Non | BF-11 · Ennemi (chaque ennemi apparaît dans le donjon avec ses pointsDeVie) | BF-11 · HerosCombat, dans TrouverEnnemiAPortee() | BF-11 · Ennemi, dans RecevoirDegats(), appelée par HerosCombat.Attaquer() | BF-11 · Ennemi, retiré du donjon quand EstMort() est vrai |

## 2. Mes classes et leur couche

| Classe | Couche | Rôle en une phrase |
|---|---|---|
| HerosCombat | Logique | Fait attaquer le héros et retire ses points de vie quand il est touché |
| Ennemi | Logique | Retire les points de vie de l'ennemi et joue l'effet d'impact et joue le son d'impact |
| BarreDeVie | Présentation | Affiche les points de vie du héros |

## 3. Constats SOLID

### C1 — Ennemi · SRP · Violé
- Ce que montre le diagramme : Ennemi a pointsDeVie, RecevoirDegats() et EstMort(), mais aussi effetImpact : ParticleSystem et sonImpact : AudioSource.
- Pourquoi c'est violé : son rôle se décrit avec trois « et » (vie, effet visuel, son). Changer l'effet d'impact oblige à modifier la classe qui gère la vie de l'ennemi.
- Proposition : effetImpact et sonImpact partent dans une nouvelle classe EffetsImpact (Présentation), avec la méthode JouerImpact(). Ennemi la reçoit par un champ assigné dans l'Inspector (association vers EffetsImpact) et l'appelle dans RecevoirDegats(). Ennemi garde pointsDeVie, RecevoirDegats() et EstMort().
- BF touchés : BF-11, BF-13, BF-14
- Issue : #43

### C2 — Ennemi · OCP · Respecté
- Ce que montre le diagramme : Ennemi n'a aucun attribut de type énumération (pas de type : TypeEnnemi); RecevoirDegats(montant) traite tous les ennemis de la même façon.
- Pourquoi c'est respecté : ajouter un nouvel ennemi (BlorpSbire, squelette) se fait avec un nouveau prefab et ses propres valeurs, sans modifier RecevoirDegats().
- BF touchés : BF-11

### C3 — HerosCombat · DIP · Respecté
- Ce que montre le diagramme : HerosCombat a Attaquer(), SubirDegats() et TrouverEnnemiAPortee(), et une association vers BarreDeVie; aucune méthode ne lit ou n'écrit PlayerPrefs ou un fichier.
- Pourquoi c'est respecté : HerosCombat décide des dégâts, mais ne range aucune donnée hors du jeu. Il donne seulement les valeurs à afficher à BarreDeVie.
- BF touchés : BF-11, BF-15
