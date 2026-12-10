
using UnityEngine;

public class GeneratedRow : MonoBehaviour
{
    private WorldTile[] tiles;

    public int ZPosition { get; private set; }
    public TileType Type { get; private set; }

    public void Initialize(int z, TileType type, WorldTile[] rowTiles)
    {
        ZPosition = z;
        Type = type;
        tiles = rowTiles;
    }

    private void OnDestroy()
    {
        if (tiles == null || WorldManager.Instance == null)
            return;

        foreach (WorldTile tile in tiles)
        {
            if (tile == null)
                continue;

            WorldManager.Instance.UnregisterTile(
                tile.GridPosition,
                tile
            );
        }
    }
}
