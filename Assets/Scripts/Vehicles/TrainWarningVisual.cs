
using System.Collections;
using UnityEngine;

public class TrainWarningVisual : MonoBehaviour
{
    [Header("Warning Lights")]
    [SerializeField] private GameObject[] blinkingLights;

    [Header("Blink Settings")]
    [SerializeField] private float blinkInterval = 0.25f;

    private Coroutine blinkRoutine;

    private void OnEnable()
    {
        blinkRoutine = StartCoroutine(BlinkLights());
    }

    private void OnDisable()
    {
        if (blinkRoutine != null)
        {
            StopCoroutine(blinkRoutine);
            blinkRoutine = null;
        }

        // Turn off all lights when the warning disappears.
        if (blinkingLights == null)
            return;

        foreach (GameObject lightObject in blinkingLights)
        {
            if (lightObject != null)
                lightObject.SetActive(false);
        }
    }

    private IEnumerator BlinkLights()
    {
        if (blinkingLights == null || blinkingLights.Length == 0)
            yield break;

        bool leftOn = true;

        while (true)
        {
            for (int i = 0; i < blinkingLights.Length; i++)
            {
                if (blinkingLights[i] != null)
                {
                    bool shouldBeOn =
                        (i % 2 == 0) == leftOn;

                    blinkingLights[i].SetActive(shouldBeOn);
                }
            }

            leftOn = !leftOn;

            yield return new WaitForSeconds(
                Mathf.Max(0.05f, blinkInterval)
            );
        }
    }
}
