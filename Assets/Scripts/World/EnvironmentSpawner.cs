
using System.Collections.Generic;
using UnityEngine;

public class EnvironmentSpawner : MonoBehaviour
{
    [Header("Obstacle Prefabs")]
    [SerializeField] private GameObject[] obstaclePrefabs;

    [Header("Normal Spawn Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float obstacleChance = 0.15f;

    [SerializeField] private int maximumObstaclesPerRow = 2;

    [Header("Starting Area Obstacles")]
    [Range(0f, 1f)]
    [SerializeField] private float startingObstacleChance = 0.8f;

    [SerializeField] private int maximumStartingObstaclesPerRow = 2;

    [Tooltip("Keeps the center columns clear. 1 means the center and one column on each side.")]
    [SerializeField] private int startingClearCenterRadius = 1;

    public void SpawnObstacles(WorldTile[] tiles)
    {
        if (!CanSpawn(tiles))
            return;

        List<WorldTile> candidates = GetValidTiles(tiles);

        SpawnOnCandidates(
            candidates,
            obstacleChance,
            maximumObstaclesPerRow
        );
    }

    public void SpawnStartingObstacles(
        WorldTile[] tiles,
        int centerX,
        Vector2Int playerStartTile)
    {
        if (!CanSpawn(tiles))
            return;

        List<WorldTile> candidates = new();

        foreach (WorldTile tile in tiles)
        {
            if (tile == null)
                continue;

            int x = Mathf.RoundToInt(tile.transform.position.x);
            int z = Mathf.RoundToInt(tile.transform.position.z);

            // Never spawn on the player's actual starting tile.
            if (x == playerStartTile.x && z == playerStartTile.y)
                continue;

            // Keep the center area clear.
            if (Mathf.Abs(x - centerX) <= startingClearCenterRadius)
                continue;

            candidates.Add(tile);
        }

        SpawnOnCandidates(
            candidates,
            startingObstacleChance,
            maximumStartingObstaclesPerRow
        );
    }

    private bool CanSpawn(WorldTile[] tiles)
    {
        return tiles != null &&
               obstaclePrefabs != null &&
               obstaclePrefabs.Length > 0;
    }

    private List<WorldTile> GetValidTiles(WorldTile[] tiles)
    {
        List<WorldTile> candidates = new();

        foreach (WorldTile tile in tiles)
        {
            if (tile != null)
                candidates.Add(tile);
        }

        return candidates;
    }

    private void SpawnOnCandidates(
        List<WorldTile> candidates,
        float chance,
        int maximumCount)
    {
        if (maximumCount <= 0 || candidates.Count == 0)
            return;

        // Shuffle candidates without modifying the original tiles array.
        for (int i = 0; i < candidates.Count; i++)
        {
            int randomIndex = Random.Range(i, candidates.Count);

            (candidates[i], candidates[randomIndex]) =
                (candidates[randomIndex], candidates[i]);
        }

        int spawnedCount = 0;

        foreach (WorldTile tile in candidates)
        {
            if (spawnedCount >= maximumCount)
                break;

            if (Random.value > chance)
                continue;

            GameObject prefab = obstaclePrefabs[
                Random.Range(0, obstaclePrefabs.Length)
            ];

            if (prefab == null)
                continue;

            Instantiate(
                prefab,
                tile.transform.position,
                Quaternion.identity,
                tile.transform
            );

            spawnedCount++;
        }
    }
}
