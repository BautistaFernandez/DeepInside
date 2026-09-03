using UnityEngine;

// ── Reproduce sonidos de pasos cuando el jugador se mueve.
// Selecciona aleatoriamente entre varios clips para evitar la repetición monótona.
// SETUP EN UNITY:
// 1. Ponelo en el GameObject del Player.
// 2. Asigná un AudioSource (puede ser uno nuevo dedicado a pasos).
// 3. Llenar el array footstepClips con 3 o 4 sonidos distintos de pasos.
// 4. Configurar el AudioSource: Output = SFX, Spatial Blend = 0 (2D), no Loop, no Play On Awake.
// ─────────────────────────────────────────────────────────────────────────────
public class PlayerFootsteps : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource footstepSource;
    [SerializeField] private AudioClip[] footstepClips;

    [Header("Timing")]
    [SerializeField] private float stepInterval = 0.5f;    // tiempo entre pasos
    [SerializeField] private float minMoveSpeed = 0.1f;    // velocidad mínima para considerar "moviéndose"

    [Header("Variación de pitch (más natural)")]
    [SerializeField] private float minPitch = 0.9f;
    [SerializeField] private float maxPitch = 1.1f;

    private Rigidbody rb;
    private float stepTimer = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (rb == null || footstepSource == null) return;
        if (footstepClips == null || footstepClips.Length == 0) return;

        // Tomamos la velocidad horizontal (ignorando el eje Y)
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        bool isMoving = horizontalVelocity.magnitude > minMoveSpeed;

        if (isMoving)
        {
            stepTimer += Time.deltaTime;

            if (stepTimer >= stepInterval)
            {
                PlayRandomFootstep();
                stepTimer = 0f;
            }
        }
        else
        {
            // Si paramos, reseteamos el timer para que el próximo paso suene apenas empieza a caminar.
            stepTimer = stepInterval;
        }
    }

    private void PlayRandomFootstep()
    {
        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        footstepSource.pitch = Random.Range(minPitch, maxPitch);
        footstepSource.PlayOneShot(clip);
    }
}
