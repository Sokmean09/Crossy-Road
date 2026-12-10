
using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Rigidbody))]
public class PlayerRiver : MonoBehaviour
{
    [Header("Support Detection")]
    [SerializeField] private float supportHeightTolerance = 0.45f;

    [SerializeField] private int landingGraceSteps = 2;

    private Rigidbody rb;
    private Collider playerCollider;

    private PlayerCollision playerCollision;

    private RiverLog currentLog;
    private RiverLog jumpLog;

    private bool isJumping;

    private Vector3 lastAppliedMovement;
    private Vector3 jumpStartMovement;

    private int supportGraceRemaining;
    private bool landingSnapPending;

    // Playable world boundaries.
    private bool hasWorldBounds;
    private float minWorldX;
    private float maxWorldX;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        playerCollider = GetComponent<Collider>();

        if (playerCollider == null)
            playerCollider = GetComponentInChildren<Collider>();

        playerCollision = GetComponent<PlayerCollision>();
    }

    // Called by WorldGenerator.
    public void ConfigureWorldBounds(float minimumX, float maximumX)
    {
        minWorldX = minimumX;
        maxWorldX = maximumX;

        hasWorldBounds = true;

        Debug.Log(
            $"Player boundaries configured: X {minWorldX} to {maxWorldX}"
        );
    }

    // Returns true when the player has crossed a boundary.
    public bool CheckWorldBoundary(Vector3 position)
    {
        if (!hasWorldBounds)
            return false;

        if (position.x >= minWorldX &&
            position.x <= maxWorldX)
        {
            return false;
        }

        currentLog = null;
        jumpLog = null;

        isJumping = false;

        Debug.Log("Player crossed the world boundary!");

        playerCollision?.DieOffWorld();

        return true;
    }

    private void OnTriggerEnter(Collider other)
    {
        UpdateSupportingLog(other);
    }

    private void OnTriggerStay(Collider other)
    {
        UpdateSupportingLog(other);
    }

    private void UpdateSupportingLog(Collider other)
    {
        if (isJumping)
            return;

        if (playerCollision != null && playerCollision.IsDead)
            return;

        RiverLog log = other.GetComponentInParent<RiverLog>();

        if (log == null)
            return;

        float playerFeetY = playerCollider != null
            ? playerCollider.bounds.min.y
            : transform.position.y;

        float heightDifference = Mathf.Abs(
            playerFeetY - log.SurfaceY
        );

        if (heightDifference > supportHeightTolerance)
        {
            if (currentLog == log)
            {
                currentLog = null;
                lastAppliedMovement = Vector3.zero;
            }

            return;
        }

        if (currentLog != log)
        {
            currentLog = log;

            lastAppliedMovement = log.TotalMovement;
        }

        landingSnapPending = false;
        supportGraceRemaining = 0;
    }

    private void OnTriggerExit(Collider other)
    {
        if (isJumping)
            return;

        RiverLog log = other.GetComponentInParent<RiverLog>();

        if (log == null)
            return;

        if (currentLog == log)
        {
            currentLog = null;
            lastAppliedMovement = Vector3.zero;
        }
    }

    private void FixedUpdate()
    {
        if (playerCollision != null && playerCollision.IsDead)
            return;

        // Check the player's current position first.
        if (CheckWorldBoundary(rb.position))
            return;

        if (isJumping)
            return;

        // Follow the current supporting log.
        if (currentLog != null)
        {
            Vector3 currentMovement = currentLog.TotalMovement;

            Vector3 movementDelta =
                currentMovement - lastAppliedMovement;

            Vector3 nextPosition =
                rb.position + movementDelta;

            // Check the destination before moving.
            if (CheckWorldBoundary(nextPosition))
                return;

            if (movementDelta.sqrMagnitude > 0.000001f)
            {
                rb.MovePosition(nextPosition);
            }

            lastAppliedMovement = currentMovement;

            return;
        }

        // Give physics time to detect a new supporting log.
        if (supportGraceRemaining > 0)
        {
            supportGraceRemaining--;
            return;
        }

        CheckUnsupportedPosition();
    }

    public void BeginJump()
    {
        isJumping = true;

        jumpLog = currentLog;

        jumpStartMovement = jumpLog != null
            ? jumpLog.TotalMovement
            : Vector3.zero;
    }

    public Vector3 GetJumpCarryOffset()
    {
        if (jumpLog == null)
            return Vector3.zero;

        return jumpLog.TotalMovement - jumpStartMovement;
    }

    public void EndJump()
    {
        isJumping = false;

        jumpLog = null;
        currentLog = null;

        lastAppliedMovement = Vector3.zero;

        supportGraceRemaining = landingGraceSteps;

        landingSnapPending = true;
    }

    private void CheckUnsupportedPosition()
    {
        if (WorldManager.Instance == null)
            return;

        int x = Mathf.RoundToInt(rb.position.x);
        int z = Mathf.RoundToInt(rb.position.z);

        WorldTile tile = WorldManager.Instance.GetTile(
            new Vector2Int(x, z)
        );

        if (tile == null)
            return;

        if (tile.Type == TileType.Water)
        {
            playerCollision?.DieInWater(
                tile.transform.position
            );

            landingSnapPending = false;

            return;
        }

        if (landingSnapPending)
        {
            Vector3 snappedPosition = rb.position;

            snappedPosition.x = Mathf.Round(snappedPosition.x);
            snappedPosition.z = Mathf.Round(snappedPosition.z);

            rb.MovePosition(snappedPosition);

            landingSnapPending = false;
        }
    }
}
