
using UnityEngine;

public class TrainCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerCollision player =
            other.GetComponentInParent<PlayerCollision>();

        if (player == null || player.IsDead)
            return;

        player.DieByVehicle();
    }
}
