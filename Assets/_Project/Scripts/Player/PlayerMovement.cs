using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private Animator animator;

    [Header("Stair Stepping")]
    [SerializeField] private Transform stepRayLower;  
    [SerializeField] private Transform stepRayUpper;
    [SerializeField] private float stepCheckDistance = 0.4f;
    [SerializeField] private float stepSmooth = 0.1f; 

    private Rigidbody rb;
    private Vector2 movementEntry;
    private PlayerControls controls;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        controls = new PlayerControls();
        controls.Player.Movement.performed += ctx => movementEntry = ctx.ReadValue<Vector2>();
        controls.Player.Movement.canceled  += ctx => movementEntry = Vector2.zero;
    }

    private void OnEnable()  => controls.Enable();
    private void OnDisable() => controls.Disable();

    private void FixedUpdate()
    {
        Vector3 movement = (transform.right * movementEntry.x) + (transform.forward * movementEntry.y);
        animator.SetFloat("Speed", movement.magnitude);

        movement.Normalize();
        Vector3 finalVelocity = movement * speed;
        finalVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = finalVelocity;

        if (movement.sqrMagnitude > 0.01f)
            HandleStairStepping(movement);
    }

    private void HandleStairStepping(Vector3 moveDir)
    {
        if (stepRayLower == null || stepRayUpper == null) return;

        Vector3 checkDir = moveDir;

        if (Physics.Raycast(stepRayLower.position, checkDir, out _, stepCheckDistance))
        {
            if (!Physics.Raycast(stepRayUpper.position, checkDir, out _, stepCheckDistance + 0.05f))
            {
                rb.position += new Vector3(0f, stepSmooth, 0f);
            }
        }
    }
}
