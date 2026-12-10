
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow Settings")]
    [SerializeField] private float followSpeed = 5f;
    [SerializeField] private float smoothTime = 0.15f;

    [Header("Side Follow")]
    [SerializeField, Range(0f, 1f)]
    private float sideFollowStrength = 0.5f;

    [SerializeField] private float maxSideOffset = 1.5f;

    private float offsetZ;
    private float highestPlayerZ;

    private float startingCameraX;
    private float startingPlayerX;

    private float currentVelocityZ;
    private float currentVelocityX;

    private void Start()
    {
        if (target == null)
        {
            Debug.LogError(
                "CameraFollow: Target is not assigned."
            );

            enabled = false;
            return;
        }

        // Preserve the camera's starting offsets.
        offsetZ = transform.position.z - target.position.z;

        startingCameraX = transform.position.x;
        startingPlayerX = target.position.x;

        highestPlayerZ = target.position.z;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        // Remember the furthest forward position.
        if (target.position.z > highestPlayerZ)
        {
            highestPlayerZ = target.position.z;
        }

        // Forward follow (Z).
        float targetZ = highestPlayerZ + offsetZ;

        float newZ = Mathf.SmoothDamp(
            transform.position.z,
            targetZ,
            ref currentVelocityZ,
            smoothTime,
            followSpeed
        );

        // Limited sideways follow (X).
        float playerSideMovement =
            target.position.x - startingPlayerX;

        float sideOffset = playerSideMovement *
                           sideFollowStrength;

        sideOffset = Mathf.Clamp(
            sideOffset,
            -maxSideOffset,
            maxSideOffset
        );

        float targetX = startingCameraX + sideOffset;

        float newX = Mathf.SmoothDamp(
            transform.position.x,
            targetX,
            ref currentVelocityX,
            smoothTime,
            followSpeed
        );

        transform.position = new Vector3(
            newX,
            transform.position.y,
            newZ
        );
    }
}
