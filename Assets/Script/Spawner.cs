using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Ordre 100 : son Start passe après celui du générateur (0), donc la map existe déjà quand on lit le sol.
[DefaultExecutionOrder(100)]
public class Spawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnEntry
    {
        public string name;
        public GameObject prefab;
        public int min = 1;
        public int max = 1;//inclusif
    }

    [SerializeField]
    private Tilemap floorTilemap, wallTilemap;
    [SerializeField]
    private List<SpawnEntry> entries = new List<SpawnEntry>();//l'ordre compte : mettre Joueur et Portail en premier
    [SerializeField, Min(0f)]
    private float minDistance = 5f;//en cases, entre deux éléments spawnés

    void Start()
    {
        Spawn();
    }

    public void Spawn()
    {
        //une case libre = du sol, sans mur ni obstacle (les rochers sont peints sur wallTilemap)
        var freeCells = new List<Vector3Int>();
        foreach (var cell in floorTilemap.cellBounds.allPositionsWithin)
        {
            if (floorTilemap.HasTile(cell) && !wallTilemap.HasTile(cell))
                freeCells.Add(cell);
        }

        for (int i = freeCells.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (freeCells[i], freeCells[j]) = (freeCells[j], freeCells[i]);
        }

        var placed = new List<Vector3Int>();
        int next = 0;
        foreach (var entry in entries)
        {
            int count = Random.Range(entry.min, entry.max + 1); //Random.Range(int, int) exclut le max, d'où le + 1
            for (int k = 0; k < count; k++)
            {
                //une case trop proche le restera (on ne fait qu'ajouter des éléments) : on peut la sauter pour de bon
                while (next < freeCells.Count && TooClose(freeCells[next], placed))
                    next++;
                if (next >= freeCells.Count)
                {
                    Debug.LogWarning($"Spawner : plus de case libre assez loin, {entry.name} n'a pas tout placé.");
                    return;
                }
                var cell = freeCells[next++];
                placed.Add(cell);
                Instantiate(entry.prefab, floorTilemap.GetCellCenterWorld(cell), Quaternion.identity);
            }
        }
    }

    private bool TooClose(Vector3Int cell, List<Vector3Int> placed)
    {
        foreach (var other in placed)
        {
            if ((cell - other).sqrMagnitude < minDistance * minDistance)
                return true;
        }
        return false;
    }
}
