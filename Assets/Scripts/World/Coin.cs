using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private float rotationSpeed = 120f;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private float floatHeight = 0.15f;

    private Vector3 startPosition;
    private bool collected;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        // Rotate the coin.
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime
        );

        // Floating animation.
        float offset = Mathf.Sin(
            Time.time * floatSpeed
        ) * floatHeight;

        transform.position = startPosition +
                             Vector3.up * offset;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

        if (player == null)
            return;

        collected = true;

        CoinManager.Instance?.CollectCoin();

        Destroy(gameObject);
    }
}