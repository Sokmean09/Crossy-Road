
using System;
using System.Collections;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    [Header("Water Death")]
    [SerializeField] private float fallDuration = 0.25f;
    [SerializeField] private float sinkDuration = 0.4f;
    [SerializeField] private float sinkDepth = 1.5f;

    [Header("Vehicle Death")]
    [SerializeField] private float vehicleDeathHeight = 2f;
    [SerializeField] private float vehicleDeathDuration = 0.5f;

    public bool IsDead { get; private set; }

    public event Action OnPlayerDied;

    public void DieInWater(Vector3 waterPosition)
    {
        if (IsDead)
            return;

        IsDead = true;

        StartCoroutine(WaterDeath(waterPosition));
    }

    public void DieByVehicle()
    {
        if (IsDead)
            return;

        IsDead = true;

        StartCoroutine(VehicleDeath());
    }

    public void DieOffWorld()
    {
        if (IsDead)
            return;

        IsDead = true;

        StartCoroutine(OffWorldDeath());
    }

    private IEnumerator WaterDeath(Vector3 waterPosition)
    {
        Vector3 startPosition = transform.position;

        yield return MoveToPosition(
            startPosition,
            waterPosition,
            fallDuration
        );

        startPosition = transform.position;

        Vector3 sinkPosition =
            startPosition + Vector3.down * sinkDepth;

        yield return MoveToPosition(
            startPosition,
            sinkPosition,
            sinkDuration
        );

        FinishDeath("Fell into water.");
    }

    private IEnumerator VehicleDeath()
    {
        Vector3 startPosition = transform.position;

        Vector3 targetPosition =
            startPosition + Vector3.up * vehicleDeathHeight;

        yield return MoveToPosition(
            startPosition,
            targetPosition,
            vehicleDeathDuration
        );

        FinishDeath("Hit by a vehicle.");
    }

    private IEnumerator OffWorldDeath()
    {
        Vector3 startPosition = transform.position;

        Vector3 fallPosition =
            startPosition + Vector3.down * 0.5f;

        yield return MoveToPosition(
            startPosition,
            fallPosition,
            fallDuration
        );

        Vector3 sinkPosition =
            fallPosition + Vector3.down * sinkDepth;

        yield return MoveToPosition(
            fallPosition,
            sinkPosition,
            sinkDuration
        );

        FinishDeath("Fell off the world.");
    }

    private IEnumerator MoveToPosition(
        Vector3 start,
        Vector3 target,
        float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            float eased = Mathf.SmoothStep(
                0f,
                1f,
                progress
            );

            transform.position = Vector3.Lerp(
                start,
                target,
                eased
            );

            yield return null;
        }

        transform.position = target;
    }

    private void FinishDeath(string reason)
    {
        Debug.Log($"PLAYER DIED: {reason}");

        OnPlayerDied?.Invoke();
        
        GameOverManager.Instance?.GameOver();
    }
}
