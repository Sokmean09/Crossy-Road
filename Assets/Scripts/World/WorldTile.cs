
using UnityEngine;

public enum TileType
{
    Grass,
    Road,
    Railway,
    Water
}

public class WorldTile : MonoBehaviour
{
    [Header("Tile Settings")]
    [SerializeField] private TileType tileType;

    public TileType Type => tileType;

    public Vector2Int GridPosition { get; private set; }

    public bool IsWalkable => tileType != TileType.Water;

    public bool IsBlocked { get; private set; }

    public void Initialize(int x, int z)
    {
        GridPosition = new Vector2Int(x, z);
    }

    public void SetBlocked(bool blocked)
    {
        IsBlocked = blocked;
    }
}
