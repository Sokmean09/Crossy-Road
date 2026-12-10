
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Train : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 18f;
    [SerializeField] private float despawnX = 25f;

    [Header("References")]
    [SerializeField] private Transform visual;
    [SerializeField] private Transform colliderTransform;

    private int direction = 1;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void Initialize(
        int movementDirection,
        float movementSpeed,
        float despawnDistance)
    {
        direction = movementDirection >= 0 ? 1 : -1;

        speed = Mathf.Max(0f, movementSpeed);
        despawnX = despawnDistance;

        // Keep the physics root unrotated.
        transform.rotation = Quaternion.identity;

        float rotationY = direction == 1 ? 90f : -90f;

        // Rotate the visual model.
        if (visual != null)
        {
            visual.localRotation = Quaternion.Euler(
                0f, rotationY, 0f
            );
        }

        // Rotate the collider independently.
        if (colliderTransform != null)
        {
            colliderTransform.localRotation = Quaternion.Euler(
                0f, rotationY, 0f
            );
        }
    }

    private void FixedUpdate()
    {
        Vector3 movement = Vector3.right *
                          direction *
                          speed *
                          Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);

        if (Mathf.Abs(rb.position.x) > despawnX)
        {
            Destroy(gameObject);
        }
    }
}
