using System;
using UnityEngine;

public class DemonInteractions : Enemy, IResettable, ILoopAware
{
    [SerializeField] private Transform player;
    [SerializeField] private Renderer demonRenderer;
    [SerializeField] private Transform neck;
    [SerializeField] private float duration = 2f;
    [SerializeField] private AudioSource scarySound2;
    [SerializeField] private Transform bedPosition;   // posición original en la cama

    private bool isLooking = false;
    private bool looked = false;
    private float timer = 0f;
    private Camera mainCamera;
    private Quaternion originalNeckRotation;
    private Vector3 originalPosition;
    private Quaternion originalRotation;

    public event Action OnDemonSeen;
    public bool Looked => looked;

    private void Start()
    {
        scarySound2.Stop();
        GetComponent<Animator>().enabled = false;
        mainCamera = Camera.main;

        originalNeckRotation = neck.rotation;
        originalPosition = transform.position;
        originalRotation = transform.rotation;
    }

    private void Update()
    {
        if (!LevelManager.Instance.DemonBed) return;

        if (!isLooking && IsVisibleFrom(mainCamera))
        {
            isLooking = true;
            scarySound2.Play();
            timer = 0f;
        }

        if (isLooking && !looked)
        {
            timer += Time.deltaTime;
            LookAtPlayer();

            if (timer >= duration)
            {
                gameObject.SetActive(false);
                looked = true;
                OnDemonSeen?.Invoke();
            }
        }
    }

    private void LookAtPlayer()
    {
        Vector3 direction = player.position - neck.position;
        neck.rotation = Quaternion.Slerp(
            neck.rotation,
            Quaternion.LookRotation(direction),
            speed * Time.deltaTime
        );
    }

    private bool IsVisibleFrom(Camera cam)
    {
        if (demonRenderer == null) return false;

        Plane[] frustumPlanes = GeometryUtility.CalculateFrustumPlanes(cam);
        if (!GeometryUtility.TestPlanesAABB(frustumPlanes, demonRenderer.bounds))
            return false;

        Vector3 origin = cam.transform.position;
        Vector3 dir = (neck.position - origin).normalized;
        float distance = Vector3.Distance(origin, neck.position);

        if (Physics.Raycast(origin, dir, out RaycastHit hit, distance + 0.1f))
        {
            if (hit.transform == neck || hit.transform.IsChildOf(transform))
                return true;
            return false;
        }

        return true;
    }

    // ── IResettable ──────────────────────────────────────────────────────────
    public void ResetObject()
    {
        isLooking = false;
        looked = false;
        timer = 0f;

        GetComponent<Animator>().enabled = false;
        transform.position = originalPosition;
        transform.rotation = originalRotation;
        neck.rotation = originalNeckRotation;

        scarySound2.Stop();

        gameObject.SetActive(false);
    }

    // ── ILoopAware ───────────────────────────────────────────────────────────
    public void OnLoopChanged(int loopNumber)
    {
        duration = Mathf.Max(0.5f, 2f - (loopNumber - 1) * 0.4f);
    }
}
