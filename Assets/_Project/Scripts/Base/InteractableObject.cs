using UnityEngine;

// ── HERENCIA ─────────────────────────────────────────────────────────

public abstract class InteractableObject : MonoBehaviour
{
    [SerializeField] protected GameObject interactionBorder;

    protected bool PlayerInRange { get; private set; } = false;
    private bool promptShown = false;

    // Cada subclase define qué pasa al presionar E.
    protected abstract void OnInteract();

    protected virtual void Update()
    {
        if (PlayerInRange && Input.GetKeyDown(KeyCode.E))
            OnInteract();
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInRange = true;
            ShowPrompt();
            interactionBorder?.SetActive(true);
        }
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInRange = false;
            HidePrompt();
            interactionBorder?.SetActive(false);
        }
    }

    protected void HideUI()
    {
        PlayerInRange = false;
        HidePrompt();
        interactionBorder?.SetActive(false);
    }

    private void ShowPrompt()
    {
        if (promptShown) return;
        promptShown = true;
        InteractionPrompt.Instance?.Show();
    }

    private void HidePrompt()
    {
        if (!promptShown) return;
        promptShown = false;
        InteractionPrompt.Instance?.Hide();
    }

    protected virtual void OnDisable()
    {
        // Evita que el prompt quede "atascado" si el objeto se desactiva mientras el player estaba cerca.
        HidePrompt();
    }
}
