using UnityEngine;

public class RiverManager : MonoBehaviour
{
    [Header("Log Prefab")]
    [SerializeField] private GameObject logPrefab;

    [Header("River Settings")]
    [SerializeField] private int logCount = 3;
    [SerializeField] private float logY = -0.5f;

    [Header("Movement")]
    [SerializeField] private Vector2 speedRange =
        new Vector2(2f, 4f);

    [SerializeField] private float wrapX = 12f;

    public void Initialize(int z, int width, GameObject prefab)
    {
        logPrefab = prefab;

        if (logPrefab == null)
        {
            Debug.LogError("RiverManager has no log prefab.");
            return;
        }

        if (logCount <= 0)
            return;

        int direction = Random.value < 0.5f ? -1 : 1;

        float speed = Random.Range(
            speedRange.x,
            speedRange.y
        );

        // Total movement loop length.
        float loopLength = wrapX * 2f;

        // Automatically distribute logs evenly around the loop.
        float spacing = loopLength / logCount;

        for (int i = 0; i < logCount; i++)
        {
            float x = -wrapX + (i * spacing);

            Vector3 position = new Vector3(
                x,
                logY,
                z
            );

            GameObject logObject = Instantiate(
                logPrefab,
                position,
                Quaternion.identity,
                transform
            );

            RiverLog log = logObject.GetComponent<RiverLog>();

            if (log != null)
            {
                log.Initialize(direction, speed, wrapX);
            }
            else
            {
                Debug.LogError(
                    $"{logPrefab.name} is missing RiverLog."
                );

                Destroy(logObject);
            }
        }
    }
}