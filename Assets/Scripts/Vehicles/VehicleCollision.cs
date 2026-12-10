
using UnityEngine;

public class VehicleCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerCollision player =
            other.GetComponentInParent<PlayerCollision>();

        if (player == null)
            return;

        if (player.IsDead)
            return;

        player.DieByVehicle();
    }
}
