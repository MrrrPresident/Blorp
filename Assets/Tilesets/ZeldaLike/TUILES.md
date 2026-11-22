# Zelda-like tilesets (ArMM1998)

Source : https://opengameart.org/content/zelda-like-tilesets-and-sprites
Licence : CC0 (aucune attribution obligatoire)

Tuiles 16x16. Coordonnées = (colonne, ligne) en partant du coin HAUT-GAUCHE de l'image.
"Nom Unity" = nom de la tuile après Slice → Grid By Cell Size 16x16 (cases vides sautées).

## Donjon : gfx/cave.png → champs de `Tailmapvisualizer`

Sol = terre brune, murs = vide noir avec bordure rocheuse (bloc 11..13 / 4..6).

| Champ (Inspector)               | Nom Unity | Tuile    | Ce qu'on voit                   |
|---------------------------------|-----------|----------|---------------------------------|
| Floor Tile                      | cave_37   | (7, 3)   | terre unie                      |
| Wall Top                        | cave_82   | (12, 6)  | bord rocheux, terre en bas      |
| Wall Side Right                 | cave_65   | (11, 5)  | bord rocheux, terre à gauche    |
| Wall Side Left                  | cave_67   | (13, 5)  | bord rocheux, terre à droite    |
| Wall Bottom                     | cave_50   | (12, 4)  | bord rocheux, terre en haut     |
| Wall Full                       | cave_66   | (12, 5)  | noir uni                        |
| Wall Inner Cornner Down Left    | cave_51   | (13, 4)  | coin, terre en haut et à droite |
| Wall Inner Cornner Down Right   | cave_49   | (11, 4)  | coin, terre en haut et à gauche |
| Wall Diagonal Cornner Down Right| cave_66   | (12, 5)  | manque dans le pack → noir uni  |
| Wall Diagonal Cornner Down Left | cave_66   | (12, 5)  | manque dans le pack → noir uni  |
| Wall Diagonal Cornner Up Right  | cave_84   | (14, 6)  | noir, rocher en bas à gauche    |
| Wall Diagonal Cornner Up Left   | cave_85   | (15, 6)  | noir, rocher en bas à droite    |

## Extérieur : gfx/Overworld.png → champs de `Tailmapvisualizer`

Sol = herbe, murs = eau avec rive blanche (mare 2..4 / 6..8, îlot 2..3 / 9..10).

| Champ (Inspector)               | Nom Unity      | Tuile    | Ce qu'on voit                   |
|---------------------------------|----------------|----------|---------------------------------|
| Floor Tile                      | Overworld_384  | (5, 10)  | herbe unie                      |
| Wall Top                        | Overworld_311  | (3, 8)   | eau, rive + herbe en bas        |
| Wall Side Right                 | Overworld_275  | (2, 7)   | eau, rive + herbe à gauche      |
| Wall Side Left                  | Overworld_277  | (4, 7)   | eau, rive + herbe à droite      |
| Wall Bottom                     | Overworld_236  | (3, 6)   | eau, rive + herbe en haut       |
| Wall Full                       | Overworld_276  | (3, 7)   | eau unie                        |
| Wall Inner Cornner Down Left    | Overworld_237  | (4, 6)   | coin, herbe en haut et à droite |
| Wall Inner Cornner Down Right   | Overworld_235  | (2, 6)   | coin, herbe en haut et à gauche |
| Wall Diagonal Cornner Down Right| Overworld_382  | (3, 10)  | eau, herbe en haut à gauche     |
| Wall Diagonal Cornner Down Left | Overworld_381  | (2, 10)  | eau, herbe en haut à droite     |
| Wall Diagonal Cornner Up Right  | Overworld_349  | (3, 9)   | eau, herbe en bas à gauche      |
| Wall Diagonal Cornner Up Left   | Overworld_348  | (2, 9)   | eau, herbe en bas à droite      |

Les 4 diagonales viennent de l'îlot : l'herbe y déborde un peu dans l'eau.
Si ça ne plaît pas, mettre Overworld_276 (eau unie) à la place.

Pour que le joueur ne marche pas sur l'eau / le vide : TilemapCollider2D sur la Tilemap des murs.

## Import dans Unity

Pixels Per Unit = 16, Filter Mode = Point, Compression = None,
Sprite Mode = Multiple, puis Sprite Editor → Slice → Grid By Cell Size 16x16.
