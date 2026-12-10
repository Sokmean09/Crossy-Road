
using UnityEngine;

public class TestWorldSpawner : MonoBehaviour
{
    [SerializeField] private TileSpawner tileSpawner;

    private void Start()
    {
        tileSpawner.SpawnRow(TileType.Grass, 6);
        tileSpawner.SpawnRow(TileType.Road, 7);
        tileSpawner.SpawnRow(TileType.Road, 8);
        tileSpawner.SpawnRow(TileType.Grass, 9);
        tileSpawner.SpawnRow(TileType.Railway, 10);
    }
}
