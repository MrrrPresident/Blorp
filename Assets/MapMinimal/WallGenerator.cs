using System.Collections.Generic;
using UnityEngine;

public static class WallGenerator
{
    public static void CreateWalls(HashSet<Vector2Int> floorPositions, Tailmapvisualizer tilemapvisualizer)
    {
        tilemapvisualizer.PaintFloorTiles(FillThinWalls(floorPositions));
        var basicWallPositions = FindWallsInDirections(floorPositions, Direction2d.cardinalDirectionsList);
        var cornerWallPositions = FindWallsInDirections(floorPositions, Direction2d.diagonalDirectionsList);

        foreach (var position in basicWallPositions)
        {
            tilemapvisualizer.PaintSingleBasicWall(position, NeighboursBinaryType(position, floorPositions, Direction2d.cardinalDirectionsList));
        }
        foreach (var position in cornerWallPositions)
        {
            tilemapvisualizer.PaintSingleCornerWall(position, NeighboursBinaryType(position, floorPositions, Direction2d.eightDirectionList));
        }
    }

    // Transforme en sol les murs trop fins (aucune tuile de rive ne sait les dessiner).
    // Les lacs fermés restent : avec les 4 coins internes, ils ont un vrai contour.
    // Modifie floorPositions et renvoie les cases ajoutées, pour qu'on les peigne en sol.
    public static HashSet<Vector2Int> FillThinWalls(HashSet<Vector2Int> floorPositions)
    {
        var added = new HashSet<Vector2Int>();
        bool changed = true;
        while (changed) // remplir une case peut en rendre une autre "fine", donc on recommence
        {
            changed = false;
            var toFill = new List<Vector2Int>();
            foreach (var wall in FindWallsInDirections(floorPositions, Direction2d.cardinalDirectionsList))
            {
                if (IsThinWall(wall, floorPositions))
                    toFill.Add(wall);
            }
            foreach (var cell in toFill)
            {
                floorPositions.Add(cell);
                added.Add(cell);
                changed = true;
            }
        }
        return added;
    }

    // Mur coincé entre deux sols opposés, ou entouré de sol sur 3 côtés
    private static bool IsThinWall(Vector2Int p, HashSet<Vector2Int> floor)
    {
        bool up = floor.Contains(p + Vector2Int.up), down = floor.Contains(p + Vector2Int.down);
        bool left = floor.Contains(p + Vector2Int.left), right = floor.Contains(p + Vector2Int.right);
        int count = (up ? 1 : 0) + (down ? 1 : 0) + (left ? 1 : 0) + (right ? 1 : 0);
        return (up && down) || (left && right) || count >= 3;
    }

    // "1" = voisin au sol, "0" = vide, dans l'ordre de la liste de directions
    private static string NeighboursBinaryType(Vector2Int position, HashSet<Vector2Int> floorPositions, List<Vector2Int> directions)
    {
        string binaryType = "";
        foreach (var direction in directions)
        {
            binaryType += floorPositions.Contains(position + direction) ? "1" : "0";
        }
        return binaryType;
    }

    private static HashSet<Vector2Int> FindWallsInDirections(HashSet<Vector2Int> floorPositions, List<Vector2Int> directionsList)
    {
        HashSet<Vector2Int> wallPositions = new HashSet<Vector2Int>();
        foreach (var position in floorPositions)
        {
            foreach (var direction in directionsList)
            {
                var neighbourPosition = position + direction;
                if (!floorPositions.Contains(neighbourPosition))
                    wallPositions.Add(neighbourPosition);
            }
        }
        return wallPositions;
    }
}
