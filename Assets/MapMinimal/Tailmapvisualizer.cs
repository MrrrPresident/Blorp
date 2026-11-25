using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Tailmapvisualizer : MonoBehaviour
{
    [SerializeField]
    private Tilemap floorTilemap, wallTilemap;
    [SerializeField]
    private TileBase floorTile, wallTop;
    [SerializeField]
    private TileBase wallSideRight, wallSideLeft, wallBottom, wallFull,
        wallInnerCornnerDownLeft, wallInnerCornnerDownRight, wallDiagonalCornnerDownRight,
        wallDiagonalCornnerDownLeft, wallDiagonalCornnerUpRight, wallDiagonalCornnerUpLeft,
        wallInnerCornnerUpLeft, wallInnerCornnerUpRight;

    public void PaintFloorTiles(IEnumerable<Vector2Int> floorPositions)
    {
        foreach (var position in floorPositions)
        {
            PaintSingleTile(floorTilemap, floorTile, position);
        }
    }

    private void PaintSingleTile(Tilemap tilemap, TileBase tile, Vector2Int position)
    {
        var tileposition = tilemap.WorldToCell((Vector3Int)position);
        tilemap.SetTile(tileposition, tile);
    }

    public void Clear()
    {
        floorTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();
    }

    internal void PaintSingleBasicWall(Vector2Int position, string binaryType)
    {
        int typeAsInt = Convert.ToInt32(binaryType, 2);
        TileBase tile = null;
        if (WallTypesHelper.wallTop.Contains(typeAsInt))
            tile = wallTop;
        else if (WallTypesHelper.wallSideRight.Contains(typeAsInt))
            tile = wallSideRight;
        else if (WallTypesHelper.wallSideLeft.Contains(typeAsInt))
            tile = wallSideLeft;
        else if (WallTypesHelper.wallBottm.Contains(typeAsInt))
            tile = wallBottom;
        else if (WallTypesHelper.wallFull.Contains(typeAsInt))
            tile = wallFull;
        else if (WallTypesHelper.wallInnerCornerUpLeft.Contains(typeAsInt))
            tile = wallInnerCornnerUpLeft;
        else if (WallTypesHelper.wallInnerCornerUpRight.Contains(typeAsInt))
            tile = wallInnerCornnerUpRight;

        if (tile != null)
            PaintSingleTile(wallTilemap, tile, position);
    }

    internal void PaintSingleCornerWall(Vector2Int position, string binaryType)
    {
        int typeAsInt = Convert.ToInt32(binaryType, 2);
        TileBase tile = null;
        if (WallTypesHelper.wallInnerCornerDownLeft.Contains(typeAsInt))
            tile = wallInnerCornnerDownLeft;
        else if (WallTypesHelper.wallInnerCornerDownRight.Contains(typeAsInt))
            tile = wallInnerCornnerDownRight;
        else if (WallTypesHelper.wallDiagonalCornerDownLeft.Contains(typeAsInt))
            tile = wallDiagonalCornnerDownLeft;
        else if (WallTypesHelper.wallDiagonalCornerDownRight.Contains(typeAsInt))
            tile = wallDiagonalCornnerDownRight;
        else if (WallTypesHelper.wallDiagonalCornerUpLeft.Contains(typeAsInt))
            tile = wallDiagonalCornnerUpLeft;
        else if (WallTypesHelper.wallDiagonalCornerUpRight.Contains(typeAsInt))
            tile = wallDiagonalCornnerUpRight;
        else if (WallTypesHelper.wallFullEightDirections.Contains(typeAsInt))
            tile = wallFull;
        else if (WallTypesHelper.wallBottmEightDirections.Contains(typeAsInt))
            tile = wallBottom;

        if (tile != null)
            PaintSingleTile(wallTilemap, tile, position);
    }
}
