
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private WorldTile parentTile;

    private void Awake()
    {
        parentTile = GetComponentInParent<WorldTile>();

        if (parentTile == null)
        {
            Debug.LogError(
                $"Obstacle {name} must be a child of a WorldTile."
            );

            return;
        }

        parentTile.SetBlocked(true);
    }

    private void OnDestroy()
    {
        if (parentTile != null)
        {
            parentTile.SetBlocked(false);
        }
    }
}
