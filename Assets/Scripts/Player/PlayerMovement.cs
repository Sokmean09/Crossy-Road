
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(0)]
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveDuration = 0.15f;

    [Header("Mobile Controls")]
    [SerializeField] private float swipeThreshold = 50f;

    [Header("References")]
    [SerializeField] private PlayerVisual playerVisual;
    [SerializeField] private PlayerCollision playerCollision;

    private Rigidbody rb;

    private bool isMoving;
    private bool isTrackingTouch;

    private Vector2 touchStartPosition;

    private Vector3 moveStartPosition;
    private Vector3 moveTargetPosition;

    private float moveElapsed;

    private WorldManager worldManager;
    private PlayerRiver playerRiver;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (playerVisual == null)
            playerVisual = GetComponentInChildren<PlayerVisual>();

        if (playerCollision == null)
            playerCollision = GetComponent<PlayerCollision>();

        playerRiver = GetComponent<PlayerRiver>();

        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.None;
    }

    private void Start()
    {
        worldManager = WorldManager.Instance;

        if (worldManager == null)
            Debug.LogError("WorldManager not found!");

        ScoreManager.Instance?.Initialize(
            Mathf.FloorToInt(rb.position.z)
        );
    }

    private void Update()
    {
        if (isMoving)
            return;

        if (playerCollision != null && playerCollision.IsDead)
            return;

        Vector3 direction = GetKeyboardInput();

        if (direction == Vector3.zero)
            direction = GetTouchInput();

        if (direction != Vector3.zero)
            TryMove(direction);
    }

    private void FixedUpdate()
    {
        if (!isMoving)
            return;

        if (playerCollision != null && playerCollision.IsDead)
        {
            isMoving = false;
            return;
        }

        moveElapsed += Time.fixedDeltaTime;

        float progress = Mathf.Clamp01(
            moveElapsed / Mathf.Max(0.01f, moveDuration)
        );

        // Include movement inherited from the starting log.
        Vector3 carryOffset = playerRiver != null
            ? playerRiver.GetJumpCarryOffset()
            : Vector3.zero;

        Vector3 nextPosition =
            Vector3.Lerp(
                moveStartPosition,
                moveTargetPosition,
                progress
            ) + carryOffset;

        rb.MovePosition(nextPosition);

        if (progress >= 1f)
        {
            isMoving = false;

            // Release the previous log and detect the new support.
            playerRiver?.EndJump();

            ScoreManager.Instance?.UpdateScore(
                Mathf.FloorToInt(moveTargetPosition.z)
            );
        }
    }

    private Vector3 GetKeyboardInput()
    {
        if (Keyboard.current == null)
            return Vector3.zero;

        if (Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.upArrowKey.wasPressedThisFrame)
            return Vector3.forward;

        if (Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame)
            return Vector3.back;

        if (Keyboard.current.aKey.wasPressedThisFrame ||
            Keyboard.current.leftArrowKey.wasPressedThisFrame)
            return Vector3.left;

        if (Keyboard.current.dKey.wasPressedThisFrame ||
            Keyboard.current.rightArrowKey.wasPressedThisFrame)
            return Vector3.right;

        return Vector3.zero;
    }

    private Vector3 GetTouchInput()
    {
        if (Touchscreen.current == null)
            return Vector3.zero;

        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame)
        {
            touchStartPosition = touch.position.ReadValue();
            isTrackingTouch = true;
        }

        if (touch.press.wasReleasedThisFrame && isTrackingTouch)
        {
            Vector2 touchEndPosition = touch.position.ReadValue();

            Vector2 swipe = touchEndPosition - touchStartPosition;

            isTrackingTouch = false;

            if (swipe.magnitude < swipeThreshold)
                return Vector3.zero;

            if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
            {
                return swipe.x > 0
                    ? Vector3.right
                    : Vector3.left;
            }

            return swipe.y > 0
                ? Vector3.forward
                : Vector3.back;
        }

        return Vector3.zero;
    }

    private void TryMove(Vector3 direction)
    {
        if (worldManager == null)
            return;

        Vector2Int currentPosition = new Vector2Int(
            Mathf.RoundToInt(rb.position.x),
            Mathf.RoundToInt(rb.position.z)
        );

        Vector2Int targetPosition = currentPosition +
            new Vector2Int(
                Mathf.RoundToInt(direction.x),
                Mathf.RoundToInt(direction.z)
            );

        if (!worldManager.TryGetTile(
            targetPosition,
            out WorldTile targetTile))
        {
            Debug.Log("No tile at destination.");
            return;
        }

        if (targetTile == null)
            return;

        if (targetTile.IsBlocked)
        {
            Debug.Log("Movement blocked by obstacle.");
            return;
        }

        StartMove(direction);
    }

    private void StartMove(Vector3 direction)
    {
        isMoving = true;

        // Remember the log supporting the player.
        playerRiver?.BeginJump();

        moveStartPosition = rb.position;
        moveTargetPosition = moveStartPosition + direction;

        moveElapsed = 0f;

        if (playerVisual != null)
        {
            playerVisual.PlayHop(direction, moveDuration);
        }
    }
}
