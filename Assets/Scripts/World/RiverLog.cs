
using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Rigidbody))]
public class RiverLog : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private float wrapX = 12f;

    [Header("References")]
    [SerializeField] private Transform visual;
    [SerializeField] private BoxCollider boxCollider;

    private int direction = 1;
    private Rigidbody rb;

    public Vector3 FrameMovement { get; private set; }
    public Vector3 TotalMovement { get; private set; }

    public float SurfaceY =>
        boxCollider != null
            ? boxCollider.bounds.max.y
            : transform.position.y;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (boxCollider == null)
            boxCollider = GetComponentInChildren<BoxCollider>();

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.None;
    }

    public void Initialize(
        int movementDirection,
        float movementSpeed,
        float boundary)
    {
        direction = movementDirection >= 0 ? 1 : -1;

        speed = Mathf.Max(0f, movementSpeed);
        wrapX = Mathf.Max(1f, boundary);

        FrameMovement = Vector3.zero;
        TotalMovement = Vector3.zero;

        transform.rotation = Quaternion.identity;

        float rotationY = direction == 1 ? 90f : -90f;

        if (visual != null)
        {
            visual.localRotation =
                Quaternion.Euler(0f, rotationY, 0f);
        }

        if (boxCollider != null)
        {
            boxCollider.transform.localRotation =
                Quaternion.Euler(0f, rotationY, 0f);
        }
    }

    private void FixedUpdate()
    {
        FrameMovement = Vector3.zero;

        Vector3 previousPosition = rb.position;
        Vector3 nextPosition = previousPosition;

        nextPosition.x += direction * speed * Time.fixedDeltaTime;

        float loopLength = wrapX * 2f;

        bool wrapped = false;

        if (direction == 1 && nextPosition.x > wrapX)
        {
            nextPosition.x -= loopLength;
            wrapped = true;
        }
        else if (direction == -1 && nextPosition.x < -wrapX)
        {
            nextPosition.x += loopLength;
            wrapped = true;
        }

        if (wrapped)
        {
            // Teleport the log, but don't carry the player
            // across the entire map.
            rb.position = nextPosition;
            return;
        }

        FrameMovement = nextPosition - previousPosition;

        TotalMovement += FrameMovement;

        rb.MovePosition(nextPosition);
    }
}
