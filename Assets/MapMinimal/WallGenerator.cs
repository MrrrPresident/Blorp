using System.Collections.Generic;
using UnityEngine;

public static class WallGenerator
{
    public static void CreateWalls(HashSet<Vector2Int> floorPositions, Tailmapvisualizer tilemapvisualizer)
    {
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
