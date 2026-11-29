using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractDungeonGenerator : MonoBehaviour
{
    [SerializeField]
    protected Tailmapvisualizer tilemapbvisualizer = null;
    [SerializeField]
    protected Vector2Int startPosition = Vector2Int.zero;

    [SerializeField]
    private bool generateOnStart = true; // une nouvelle map à chaque chargement de la scène

    void Start()
    {
        if (generateOnStart) GenerateDunguon();
    }

    public void GenerateDunguon()
    {
        tilemapbvisualizer.Clear();
        RunProceduralGeneration();

    }
    public abstract void RunProceduralGeneration();
}
