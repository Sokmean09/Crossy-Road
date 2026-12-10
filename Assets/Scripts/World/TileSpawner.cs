using UnityEngine;

public class TileSpawner : MonoBehaviour
{
    [Header("Tile Prefabs")]
    [SerializeField] private GameObject grassPrefab;
    [SerializeField] private GameObject roadPrefab;
    [SerializeField] private GameObject railwayPrefab;
    [SerializeField] private GameObject waterPrefab;

    [Header("Generation")]
    [SerializeField] private int defaultWidth = 5;
    [SerializeField] private float tileY = -0.1f;
    [SerializeField] private float waterYOffset = -0.3f;

    public WorldTile[] SpawnRow(
        TileType type,
        int z,
        int width,
        int centerX,
        Transform parent)
    {
        GameObject prefab = GetPrefab(type);

        if (prefab == null)
        {
            Debug.LogError($"Missing prefab for tile type: {type}");
            return new WorldTile[0];
        }

        WorldTile[] spawnedTiles = new WorldTile[width];

        int startX = centerX - width / 2;

        // Lower only water tiles.
        float yOffset = type == TileType.Water ? waterYOffset : 0f;
        float spawnY = tileY + yOffset;

        for (int i = 0; i < width; i++)
        {
            int x = startX + i;

            Vector3 position = new Vector3(x, spawnY, z);

            GameObject tileObject = Instantiate(
                prefab,
                position,
                Quaternion.identity,
                parent
            );

            WorldTile tile = tileObject.GetComponent<WorldTile>();

            if (tile == null)
            {
                Debug.LogError(
                    $"{prefab.name} is missing a WorldTile component."
                );

                Destroy(tileObject);
                continue;
            }

            tile.Initialize(x, z);
            WorldManager.Instance.RegisterTile(tile);

            spawnedTiles[i] = tile;
        }

        return spawnedTiles;
    }

    public void SpawnRow(
        TileType type,
        int z,
        int width = 0,
        int centerX = 0)
    {
        if (width <= 0)
            width = defaultWidth;

        SpawnRow(type, z, width, centerX, transform);
    }

    private GameObject GetPrefab(TileType type)
    {
        return type switch
        {
            TileType.Grass => grassPrefab,
            TileType.Road => roadPrefab,
            TileType.Railway => railwayPrefab,
            TileType.Water => waterPrefab,
            _ => null
        };
    }
}