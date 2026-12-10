
using UnityEngine;

public class TrafficLane : MonoBehaviour
{
    [Header("Traffic Settings")]
    [SerializeField] private int direction = 1;
    [SerializeField] private float vehicleSpeed = 4f;
    [SerializeField] private float spawnInterval = 2.5f;
    [SerializeField] private float spawnX = 12f;
    [SerializeField] private float laneZ;

    [Header("Vehicle Prefabs")]
    [SerializeField] private GameObject[] vehiclePrefabs;

    private float spawnTimer;
    private bool configured;

    public void Configure(
        int movementDirection,
        float speed,
        float interval,
        float z,
        GameObject[] prefabs)
    {
        direction = movementDirection >= 0 ? 1 : -1;
        vehicleSpeed = speed;
        spawnInterval = Mathf.Max(0.1f, interval);
        laneZ = z;
        vehiclePrefabs = prefabs;

        configured = true;
        spawnTimer = Random.Range(0f, spawnInterval);
    }

    private void Start()
    {
        if (!configured)
        {
            direction = direction >= 0 ? 1 : -1;
            spawnTimer = Random.Range(0f, spawnInterval);
        }
    }

    private void Update()
    {
        if (vehiclePrefabs == null || vehiclePrefabs.Length == 0)
            return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnVehicle();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnVehicle()
    {
        GameObject prefab = vehiclePrefabs[
            Random.Range(0, vehiclePrefabs.Length)
        ];

        if (prefab == null)
            return;

        float startX = spawnX * -direction;

        Vector3 position = new Vector3(
            startX,
            0f,
            laneZ
        );

        GameObject vehicleObject = Instantiate(
            prefab,
            position,
            Quaternion.identity,
            transform
        );

        Vehicle vehicle = vehicleObject.GetComponent<Vehicle>();

        if (vehicle != null)
        {
            vehicle.Initialize(direction, vehicleSpeed);
        }
        else
        {
            Debug.LogError(
                $"{prefab.name} is missing the Vehicle component."
            );
        }
    }
}
