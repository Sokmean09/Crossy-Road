
using UnityEngine;

public class TrainWarningBillboard : MonoBehaviour
{
    private Camera targetCamera;

    private void LateUpdate()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera == null)
            return;

        Vector3 direction =
            targetCamera.transform.position - transform.position;

        // Keep the sign upright.
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation(
            direction.normalized,
            Vector3.up
        );
    }
}
