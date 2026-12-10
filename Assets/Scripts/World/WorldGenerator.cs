
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private TileSpawner tileSpawner;
    [SerializeField] private EnvironmentSpawner environmentSpawner;

    [Header("Collectibles")]
    [SerializeField] private CoinSpawner coinSpawner;

    [Header("Traffic")]
    [SerializeField] private GameObject[] vehiclePrefabs;

    [Header("World Settings")]
    [SerializeField] private int worldWidth = 5;
    [SerializeField] private int centerX = 0;
    [SerializeField] private int startingZ = 0;
    [SerializeField] private int safeStartingRows = 3;

    [Header("Generation Distance")]
    [SerializeField] private int rowsAhead = 12;
    [SerializeField] private int rowsBehind = 8;

    [Header("Road Settings")]
    [SerializeField] private Vector2 vehicleSpeedRange =
        new Vector2(3f, 6f);

    [SerializeField] private Vector2 spawnIntervalRange =
        new Vector2(2f, 3.5f);

    [Header("River Settings")]
    [SerializeField] private GameObject riverLogPrefab;

    [Header("Railway / Train Settings")]
    [SerializeField] private GameObject trainPrefab;
    [SerializeField] private GameObject trainWarningIndicatorPrefab;

    [SerializeField] private Vector2 trainSpeedRange =
        new Vector2(18f, 18f);

    [SerializeField] private float trainSpawnX = 25f;
    [SerializeField] private float trainDespawnX = 25f;
    [SerializeField] private float trainY = 0f;

    [SerializeField] private Vector2 trainIntervalRange =
        new Vector2(12f, 18f);

    [SerializeField] private float trainWarningDuration = 2.5f;

    [SerializeField] private Vector3 warningIndicatorLocalPosition =
        new Vector3(0f, 0.5f, 0f);

    [Header("Side Terrain Visuals")]
    [Tooltip("Visual-only prefabs. Do not include WorldTile.cs or colliders.")]
    [SerializeField] private GameObject sideGrassPrefab;

    [SerializeField] private GameObject sideRoadPrefab;

    [SerializeField] private GameObject sideRailwayPrefab;

    [SerializeField] private GameObject sideWaterPrefab;

    [Header("Side Decorations")]
    [SerializeField] private GameObject[] sideDecorationPrefabs;

    [SerializeField] private int decorativeColumns = 24;

    [Range(0f, 1f)]
    [SerializeField] private float sideDecorationChance = 0.22f;

    [SerializeField] private int maximumSideDecorationsPerRow = 3;

    [SerializeField] private float sideGroundYOffset = 0f;

    [SerializeField] private float sideDecorationYOffset = 0.1f;

    [SerializeField] private bool randomDecorationRotation = true;

    private readonly List<GeneratedRow> generatedRows = new();

    private int nextZ;

    private Vector2Int playerStartTile;

    private PlayerRiver playerRiver;

    private float playableMinX;
    private float playableMaxX;

    private void Start()
    {
        if (player == null || tileSpawner == null)
        {
            Debug.LogError(
                "WorldGenerator is missing its Player or TileSpawner reference."
            );

            enabled = false;
            return;
        }

        playerRiver = player.GetComponent<PlayerRiver>();

        if (playerRiver == null)
        {
            playerRiver = player.GetComponentInChildren<PlayerRiver>();
        }

        if (playerRiver == null)
        {
            Debug.LogError(
                "PlayerRiver was not found on the Player."
            );
        }

        // Initial boundary values.
        // These will be refined using the actual generated tile positions.
        playableMinX = centerX - worldWidth * 0.5f;
        playableMaxX = centerX + worldWidth * 0.5f;

        playerRiver?.ConfigureWorldBounds(
            playableMinX,
            playableMaxX
        );

        playerStartTile = new Vector2Int(
            Mathf.RoundToInt(player.position.x),
            Mathf.RoundToInt(player.position.z)
        );

        nextZ = startingZ;

        // Generate safe starting grass rows.
        for (int i = 0; i < safeStartingRows; i++)
        {
            GenerateRow(TileType.Grass, true);
        }

        GenerateAhead();
    }

    private void Update()
    {
        GenerateAhead();
        RemoveOldRows();
    }

    private void GenerateAhead()
    {
        int playerZ = Mathf.FloorToInt(player.position.z);

        int targetZ = playerZ + rowsAhead;

        while (nextZ <= targetZ)
        {
            GenerateRow(GetRandomRowType());
        }
    }

    private TileType GetRandomRowType()
    {
        int roll = Random.Range(0, 100);

        if (roll < 40)
            return TileType.Grass;

        if (roll < 80)
            return TileType.Road;

        if (roll < 90)
            return TileType.Railway;

        return TileType.Water;
    }

    private void GenerateRow(
        TileType type,
        bool isSafeStartingRow = false)
    {
        GameObject rowObject = new GameObject(
            $"GeneratedRow_{nextZ}_{type}"
        );

        rowObject.transform.SetParent(transform);
        rowObject.transform.position = Vector3.zero;

        GeneratedRow generatedRow =
            rowObject.AddComponent<GeneratedRow>();

        WorldTile[] tiles = tileSpawner.SpawnRow(
            type,
            nextZ,
            worldWidth,
            centerX,
            rowObject.transform
        );

        generatedRow.Initialize(nextZ, type, tiles);

        // Get actual playable boundaries from generated tiles.
        if (TryGetTileBounds(
            tiles,
            out float minTileX,
            out float maxTileX,
            out float tileY))
        {
            playableMinX = minTileX - 0.5f;
            playableMaxX = maxTileX + 0.5f;

            playerRiver?.ConfigureWorldBounds(
                playableMinX,
                playableMaxX
            );

            // Generate visual scenery outside playable tiles.
            SpawnSideScenery(
            rowObject.transform,
            nextZ,
            minTileX,
            maxTileX,
            tileY,
            type
        );
        }

        generatedRows.Add(generatedRow);

        if (type == TileType.Grass)
        {
            if (environmentSpawner != null)
            {
                if (isSafeStartingRow)
                {
                    environmentSpawner.SpawnStartingObstacles(
                        tiles,
                        centerX,
                        playerStartTile
                    );
                }
                else
                {
                    environmentSpawner.SpawnObstacles(tiles);
                }
            }

            if (coinSpawner != null)
            {
                coinSpawner.SpawnCoins(
                    tiles,
                    rowObject.transform
                );
            }
        }

        if (type == TileType.Road)
        {
            CreateTrafficLane(rowObject.transform, nextZ);
        }

        if (type == TileType.Water)
        {
            RiverManager river =
                rowObject.AddComponent<RiverManager>();

            river.Initialize(
                nextZ,
                worldWidth,
                riverLogPrefab
            );
        }

        if (type == TileType.Railway)
        {
            CreateTrainLane(rowObject.transform, nextZ);
        }

        nextZ++;
    }

    private bool TryGetTileBounds(
        WorldTile[] tiles,
        out float minX,
        out float maxX,
        out float tileY)
    {
        minX = float.MaxValue;
        maxX = float.MinValue;
        tileY = 0f;

        if (tiles == null || tiles.Length == 0)
            return false;

        bool foundTile = false;

        foreach (WorldTile tile in tiles)
        {
            if (tile == null)
                continue;

            Vector3 position = tile.transform.position;

            minX = Mathf.Min(minX, position.x);
            maxX = Mathf.Max(maxX, position.x);

            if (!foundTile)
            {
                tileY = position.y;
                foundTile = true;
            }
        }

        return foundTile;
    }

    private void SpawnSideScenery(
        Transform rowParent,
        int z,
        float minTileX,
        float maxTileX,
        float tileY,
        TileType type)
    {
        if (decorativeColumns <= 0)
            return;

        GameObject sidePrefab = GetSideTerrainPrefab(type);

        if (sidePrefab == null)
        {
            Debug.LogWarning(
                $"Missing side terrain prefab for {type} at row {z}."
            );

            return;
        }

        List<Vector3> decorationPositions = new();

        float groundY = tileY + sideGroundYOffset;

        for (int i = 1; i <= decorativeColumns; i++)
        {
            float leftX = minTileX - i;
            float rightX = maxTileX + i;

            Vector3 leftPosition = new Vector3(
                leftX,
                groundY,
                z
            );

            Vector3 rightPosition = new Vector3(
                rightX,
                groundY,
                z
            );

            // Extend the matching terrain on both sides.
            Instantiate(
                sidePrefab,
                leftPosition,
                Quaternion.identity,
                rowParent
            );

            Instantiate(
                sidePrefab,
                rightPosition,
                Quaternion.identity,
                rowParent
            );

            // Only grass rows receive trees, bushes and rocks.
            if (type == TileType.Grass)
            {
                decorationPositions.Add(leftPosition);
                decorationPositions.Add(rightPosition);
            }
        }

        if (type == TileType.Grass)
        {
            SpawnSideObjects(
                rowParent,
                decorationPositions
            );
        }
    }

    private GameObject GetSideTerrainPrefab(TileType type)
    {
        switch (type)
        {
            case TileType.Grass:
                return sideGrassPrefab;

            case TileType.Road:
                return sideRoadPrefab;

            case TileType.Railway:
                return sideRailwayPrefab;

            case TileType.Water:
                return sideWaterPrefab;

            default:
                return null;
        }
    }

    private void SpawnSideObjects(
        Transform rowParent,
        List<Vector3> positions)
    {
        if (sideDecorationPrefabs == null ||
            sideDecorationPrefabs.Length == 0 ||
            maximumSideDecorationsPerRow <= 0)
        {
            return;
        }

        // Shuffle candidate positions.
        for (int i = 0; i < positions.Count; i++)
        {
            int randomIndex = Random.Range(i, positions.Count);

            (positions[i], positions[randomIndex]) =
                (positions[randomIndex], positions[i]);
        }

        int spawnedCount = 0;

        foreach (Vector3 groundPosition in positions)
        {
            if (spawnedCount >= maximumSideDecorationsPerRow)
                break;

            if (Random.value > sideDecorationChance)
                continue;

            GameObject prefab = sideDecorationPrefabs[
                Random.Range(0, sideDecorationPrefabs.Length)
            ];

            if (prefab == null)
                continue;

            Vector3 spawnPosition = groundPosition +
                Vector3.up * sideDecorationYOffset;

            Quaternion rotation = randomDecorationRotation
                ? Quaternion.Euler(
                    0f,
                    Random.Range(0f, 360f),
                    0f
                )
                : Quaternion.identity;

            Instantiate(
                prefab,
                spawnPosition,
                rotation,
                rowParent
            );

            spawnedCount++;
        }
    }

    private void CreateTrafficLane(Transform rowParent, int z)
    {
        GameObject laneObject = new GameObject(
            $"TrafficLane_{z}"
        );

        laneObject.transform.SetParent(rowParent);
        laneObject.transform.position = Vector3.zero;

        TrafficLane lane =
            laneObject.AddComponent<TrafficLane>();

        int direction = Random.value < 0.5f ? -1 : 1;

        float speed = Random.Range(
            vehicleSpeedRange.x,
            vehicleSpeedRange.y
        );

        float interval = Random.Range(
            spawnIntervalRange.x,
            spawnIntervalRange.y
        );

        lane.Configure(
            direction,
            speed,
            interval,
            z,
            vehiclePrefabs
        );
    }

    private void CreateTrainLane(Transform rowParent, int z)
    {
        if (trainPrefab == null)
        {
            Debug.LogWarning(
                $"Train prefab is missing. Railway row {z} will have no train."
            );

            return;
        }

        GameObject laneObject = new GameObject(
            $"TrainWarning_{z}"
        );

        laneObject.transform.SetParent(rowParent);

        laneObject.transform.position = new Vector3(
            0f,
            0f,
            z
        );

        TrainWarning trainWarning =
            laneObject.AddComponent<TrainWarning>();

        int direction = Random.value < 0.5f ? -1 : 1;

        float speed = Random.Range(
            trainSpeedRange.x,
            trainSpeedRange.y
        );

        float interval = Random.Range(
            Mathf.Min(trainIntervalRange.x, trainIntervalRange.y),
            Mathf.Max(trainIntervalRange.x, trainIntervalRange.y)
        );

        trainWarning.Configure(
            trainPrefab,
            trainWarningIndicatorPrefab,
            speed,
            trainSpawnX,
            trainDespawnX,
            trainY,
            direction,
            z,
            interval,
            trainWarningDuration,
            warningIndicatorLocalPosition
        );
    }

    private void RemoveOldRows()
    {
        int playerZ = Mathf.FloorToInt(player.position.z);

        int removeBeforeZ = playerZ - rowsBehind;

        for (int i = generatedRows.Count - 1; i >= 0; i--)
        {
            GeneratedRow row = generatedRows[i];

            if (row == null)
            {
                generatedRows.RemoveAt(i);
                continue;
            }

            if (row.ZPosition < removeBeforeZ)
            {
                generatedRows.RemoveAt(i);

                Destroy(row.gameObject);
            }
        }
    }
}
