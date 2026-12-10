using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Coin Settings")]
    [SerializeField] private GameObject coinPrefab;

    [SerializeField] private float coinY = 0.5f;

    [Header("Spawn Chance")]
    [Range(0f, 1f)]
    [SerializeField] private float spawnChance = 0.5f;

    public void SpawnCoins(WorldTile[] tiles, Transform parent)
    {
        if (coinPrefab == null || tiles == null)
            return;

        // Random chance to spawn a coin on this row.
        if (Random.value > spawnChance)
            return;

        List<WorldTile> availableTiles = new();

        foreach (WorldTile tile in tiles)
        {
            if (tile == null)
                continue;

            // Coins only spawn on unblocked grass tiles.
            if (tile.Type == TileType.Grass &&
                !tile.IsBlocked)
            {
                availableTiles.Add(tile);
            }
        }

        if (availableTiles.Count == 0)
            return;

        WorldTile selectedTile = availableTiles[
            Random.Range(0, availableTiles.Count)
        ];

        Vector3 position = selectedTile.transform.position;
        position.y += coinY;

        Instantiate(
            coinPrefab,
            position,
            Quaternion.identity,
            parent
        );
    }
}