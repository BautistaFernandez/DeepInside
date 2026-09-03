using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DemonPeek : MonoBehaviour
{
    [Header("Demonio")]
    [SerializeField] private GameObject demon;
    [SerializeField] private Animator demonAnimator;
    [SerializeField] private Transform spawnPoint;

    [Header("Luces a parpadear")]
    [SerializeField] private List<Light> houseLights;
    [SerializeField] private float flickerDuration = 2f;
    [SerializeField] private float minFlickerInterval = 0.05f;
    [SerializeField] private float maxFlickerInterval = 0.3f;

    [Header("Tiempo que el demonio queda visible tras el corte")]
    [SerializeField] private float timeAfterPowerCut = 1f;

    [Header("Activación")]
    [SerializeField] private int activateOnLoop = 2;

    [Header("Audio")]
    [SerializeField] private AudioController audioController;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;
        if (LevelManager.Instance.CurrentLoop != activateOnLoop) return;

        triggered = true;
        StartCoroutine(PeekSequence());
    }

    private IEnumerator PeekSequence()
    {

        demon.SetActive(true);
        demon.transform.position = spawnPoint.position;
        demon.transform.rotation = spawnPoint.rotation;

        if (demonAnimator != null)
            demonAnimator.enabled = false;

        audioController.TransitionToTension(); // Transition to tension 02

        Coroutine flicker = StartCoroutine(FlickerLights());
        yield return new WaitForSeconds(flickerDuration);
        StopCoroutine(flicker);

        LevelManager.Instance.ForceCutPower();

        yield return new WaitForSeconds(timeAfterPowerCut);
        demon.SetActive(false);
    }

    private IEnumerator FlickerLights()
    {
        while (true)
        {
            foreach (Light l in houseLights)
                if (l != null) l.enabled = !l.enabled;

            // audioController.TransitionToTension(); // Transition to tension 02

            float wait = Random.Range(minFlickerInterval, maxFlickerInterval);
            yield return new WaitForSeconds(wait);
        }
    }
}
