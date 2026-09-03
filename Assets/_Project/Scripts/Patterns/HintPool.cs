using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// ── PATRÓN POOL ───────────────────────────────────────────────────────────────
public class HintPool : MonoBehaviour
{
    [SerializeField] private GameObject hintPanelPrefab;
    [SerializeField] private int poolSize = 4;

    //queue
    private Queue<GameObject> pool = new Queue<GameObject>();

    private void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject panel = Instantiate(hintPanelPrefab, transform);
            panel.SetActive(false);
            pool.Enqueue(panel);
        }
    }

    // Muestra un mensaje de hint durante 'duration' segundos.
    public void ShowMessage(string message, float duration)
    {
        if (pool.Count == 0)
        {
            Debug.LogWarning("HintPool: no hay paneles disponibles.");
            return;
        }

        GameObject panel = pool.Dequeue();
        panel.GetComponentInChildren<TextMeshProUGUI>().text = message;
        panel.SetActive(true);
        StartCoroutine(ReturnToPool(panel, duration));
    }

    private IEnumerator ReturnToPool(GameObject panel, float duration)
    {
        yield return new WaitForSeconds(duration);
        panel.SetActive(false);
        pool.Enqueue(panel);
    }
}
