
using System.Collections.Generic;
using UnityEngine;

public class WorldManager : MonoBehaviour
{
    public static WorldManager Instance { get; private set; }

    private readonly Dictionary<Vector2Int, WorldTile> tiles = new();

    public int TileCount => tiles.Count;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        WorldTile[] existingTiles =
            FindObjectsByType<WorldTile>(FindObjectsSortMode.None);

        foreach (WorldTile tile in existingTiles)
        {
            RegisterTile(tile);
        }
    }

    public void RegisterTile(WorldTile tile)
    {
        if (tile == null)
            return;

        Vector2Int position = new Vector2Int(
            Mathf.RoundToInt(tile.transform.position.x),
            Mathf.RoundToInt(tile.transform.position.z)
        );

        tile.Initialize(position.x, position.y);
        tiles[position] = tile;
    }

    public void UnregisterTile(Vector2Int position, WorldTile tile)
    {
        if (tiles.TryGetValue(position, out WorldTile existingTile)
            && existingTile == tile)
        {
            tiles.Remove(position);
        }
    }

    public bool TryGetTile(Vector2Int position, out WorldTile tile)
    {
        return tiles.TryGetValue(position, out tile);
    }

    public WorldTile GetTile(Vector2Int position)
    {
        tiles.TryGetValue(position, out WorldTile tile);
        return tile;
    }

    public bool HasTile(Vector2Int position)
    {
        return tiles.ContainsKey(position);
    }

    public void RemoveTile(Vector2Int position)
    {
        if (!tiles.TryGetValue(position, out WorldTile tile))
            return;

        tiles.Remove(position);

        if (tile != null)
            Destroy(tile.gameObject);
    }
}
