
using System.Collections;
using UnityEngine;

public class TrainWarning : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private GameObject trainPrefab;
    [SerializeField] private GameObject warningIndicatorPrefab;

    [Header("Train")]
    [SerializeField] private float trainSpeed = 18f;
    [SerializeField] private float spawnX = 25f;
    [SerializeField] private float despawnX = 25f;
    [SerializeField] private float trainY = 0f;

    [Header("Lane")]
    [SerializeField] private int direction = 1;
    [SerializeField] private float laneZ = 10f;

    [Header("Timing")]
    [SerializeField] private float interval = 15f;
    [SerializeField] private float warningDuration = 2.5f;

    [Header("Warning Visual")]
    [SerializeField] private Vector3 warningIndicatorLocalPosition =
        new Vector3(0f, 0.5f, 0f);

    private GameObject warningIndicator;

    public void Configure(
        GameObject train,
        GameObject indicatorPrefab,
        float speed,
        float spawnDistance,
        float despawnDistance,
        float height,
        int movementDirection,
        int z,
        float trainInterval,
        float warningTime,
        Vector3 indicatorLocalPosition)
    {
        trainPrefab = train;
        warningIndicatorPrefab = indicatorPrefab;

        trainSpeed = speed;
        spawnX = spawnDistance;
        despawnX = despawnDistance;
        trainY = height;

        direction = movementDirection >= 0 ? 1 : -1;
        laneZ = z;

        interval = trainInterval;
        warningDuration = warningTime;

        warningIndicatorLocalPosition =
            indicatorLocalPosition;
    }

    private void Start()
    {
        if (trainPrefab == null)
        {
            Debug.LogError(
                $"Train prefab is missing on railway lane {laneZ}!"
            );

            enabled = false;
            return;
        }

        // Create the warning indicator for this railway row.
        if (warningIndicatorPrefab != null)
        {
            warningIndicator = Instantiate(
                warningIndicatorPrefab,
                transform
            );

            warningIndicator.transform.localPosition =
                warningIndicatorLocalPosition;

            warningIndicator.SetActive(false);
        }

        StartCoroutine(TrainCycle());
    }

    private IEnumerator TrainCycle()
    {
        while (true)
        {
            // Wait before warning the player.
            yield return new WaitForSeconds(
                Mathf.Max(0.1f, interval)
            );

            if (warningIndicator != null)
            {
                warningIndicator.SetActive(true);
            }

            Debug.Log(
                $"WARNING: Train approaching on railway row {laneZ}!"
            );

            yield return new WaitForSeconds(
                Mathf.Max(0f, warningDuration)
            );

            if (warningIndicator != null)
            {
                warningIndicator.SetActive(false);
            }

            SpawnTrain();
        }
    }

    private void SpawnTrain()
    {
        // Spawn outside the world on the opposite side
        // from the train's movement direction.
        float startX = spawnX * -direction;

        Vector3 position = new Vector3(
            startX,
            trainY,
            laneZ
        );

        GameObject trainObject = Instantiate(
            trainPrefab,
            position,
            Quaternion.identity
        );

        Train train = trainObject.GetComponent<Train>();

        if (train == null)
        {
            Debug.LogError(
                "Train prefab is missing the Train component!"
            );

            Destroy(trainObject);
            return;
        }

        train.Initialize(
            direction,
            trainSpeed,
            despawnX
        );
    }
}
