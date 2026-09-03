using System;
using UnityEngine;

public class KeyInteractions : InteractableObject, IResettable
{
    [SerializeField] private AudioSource pickSound;

    private bool keyGot = false;
    public bool KeyGot => keyGot;

    // Evento que notifica al LevelManager cuando el jugador recoge la llave.
    public event Action OnKeyCollected;

    private void Start()
    {
        pickSound.Stop();
    }

    protected override void OnInteract()
    {
        if (keyGot) return;

        pickSound.Play();
        keyGot = true;
        HideUI();
        gameObject.SetActive(false);

        OnKeyCollected?.Invoke();
    }

    // ── IResettable ──────────────────────────────────────────────────────────
    public void ResetObject()
    {
        keyGot = false;
        HideUI();
        gameObject.SetActive(true);
    }
}
