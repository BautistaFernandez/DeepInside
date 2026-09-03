using UnityEngine;

// ── Raycast desde la cámara para detectar Pickables y permitir recogerlos.
// InteractionPrompt (singleton).

public class PickupRaycaster : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField] private float pickupDistance = 3f;

    private Pickable currentTarget;
    private bool promptShown = false;

    private void Update()
    {
        DetectPickable();

        if (currentTarget != null && Input.GetKeyDown(KeyCode.E))
            currentTarget.OnPickup();
    }

    private void DetectPickable()
    {
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, pickupDistance))
        {
            if (hit.collider.TryGetComponent(out Pickable pickable))
            {
                if (currentTarget != pickable)
                {
                    currentTarget = pickable;
                    ShowPrompt();
                }
                return;
            }
        }

        if (currentTarget != null)
        {
            currentTarget = null;
            HidePrompt();
        }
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

    private void OnDisable() => HidePrompt();
}
