using UnityEngine;

// ── INTERFACE: ILoopAware ────────────────────────────────────────────────────
// Activa un conjunto de GameObjects cuando el juego entra en un loop específico.
// Se usa para mostrar las hojas con números, fotos, linterna, keypad, etc.
// en el loop 2 (o el que configures).
// ─────────────────────────────────────────────────────────────────────────────
public class LoopContent : MonoBehaviour, ILoopAware
{
    [SerializeField] private int activateOnLoop = 2;
    [SerializeField] private GameObject[] objectsToActivate;

    private void Start()
    {
        foreach (GameObject obj in objectsToActivate)
            if (obj != null) obj.SetActive(false);

        LevelManager.Instance.OnLoopChanged += OnLoopChanged;
    }

    private void OnDestroy()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.OnLoopChanged -= OnLoopChanged;
    }

    public void OnLoopChanged(int loopNumber)
    {
        if (loopNumber >= activateOnLoop)
        {
            foreach (GameObject obj in objectsToActivate)
                if (obj != null) obj.SetActive(true);
        }
    }
}
