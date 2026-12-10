
using System.Collections;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 15f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 0.35f;

    [Header("Squash and Stretch")]
    [SerializeField] private float squashAmount = 0.15f;
    [SerializeField] private float stretchAmount = 0.12f;

    private Vector3 initialPosition;
    private Vector3 initialScale;

    private Quaternion targetRotation;

    private Coroutine animationCoroutine;

    private void Awake()
    {
        initialPosition = transform.localPosition;
        initialScale = transform.localScale;

        targetRotation = transform.localRotation;
    }

    public void PlayHop(Vector3 direction, float duration)
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }

        animationCoroutine = StartCoroutine(
            HopAnimation(direction, duration)
        );
    }

    private IEnumerator HopAnimation(
        Vector3 direction,
        float duration)
    {
        // Calculate the character's target rotation.
        float angle = Mathf.Atan2(
            direction.x,
            direction.z
        ) * Mathf.Rad2Deg;

        targetRotation = Quaternion.Euler(
            0f,
            angle,
            0f
        );

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            // Smoothly rotate toward movement direction.
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                targetRotation,
                1f - Mathf.Exp(-rotationSpeed * Time.deltaTime)
            );

            // Jump arc.
            float jump = Mathf.Sin(
                progress * Mathf.PI
            ) * jumpHeight;

            Vector3 position = initialPosition;
            position.y += jump;

            transform.localPosition = position;

            // Stretch during takeoff and squash on landing.
            Vector3 scale = initialScale;

            if (progress < 0.5f)
            {
                float t = progress / 0.5f;

                scale.y *= 1f + stretchAmount * t;
                scale.x *= 1f - stretchAmount * 0.3f * t;
                scale.z *= 1f - stretchAmount * 0.3f * t;
            }
            else
            {
                float t = (progress - 0.5f) / 0.5f;

                float squash = Mathf.Sin(t * Mathf.PI);

                scale.y *= 1f - squashAmount * squash;
                scale.x *= 1f + squashAmount * 0.5f * squash;
                scale.z *= 1f + squashAmount * 0.5f * squash;
            }

            transform.localScale = scale;

            yield return null;
        }

        // Restore original visual transform.
        transform.localPosition = initialPosition;
        transform.localScale = initialScale;
        transform.localRotation = targetRotation;

        animationCoroutine = null;
    }
}
