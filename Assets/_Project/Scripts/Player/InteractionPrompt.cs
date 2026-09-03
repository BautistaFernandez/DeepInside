using TMPro;
using UnityEngine;

public class InteractionPrompt : MonoBehaviour
{
    public static InteractionPrompt Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI promptText;
    [SerializeField] private string defaultMessage = "Press [E]";

    private int activeCount = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }

    // Muestra el prompt con el texto por defecto.
    public void Show()
    {
        activeCount++;
        if (promptText == null) return;
        promptText.text = defaultMessage;
        promptText.gameObject.SetActive(true);
    }

    // Oculta el prompt. Solo lo oculta si ya no hay ningún otro script pidiéndolo.
    public void Hide()
    {
        activeCount = Mathf.Max(0, activeCount - 1);
        if (activeCount == 0 && promptText != null)
            promptText.gameObject.SetActive(false);
    }

    // Reset duro: oculta el prompt sin importar el contador (para cambios de loop).
    public void ForceHide()
    {
        activeCount = 0;
        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }
}
