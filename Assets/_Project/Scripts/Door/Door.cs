using System;
using UnityEngine;

public class Door : InteractableObject, IResettable, ILoopAware
{
    [Header("Loop 2+: Pensamiento al primer intento")]
    //[SerializeField, TextArea] private string firstAttemptThought = "Necesito un código...";

    [Header("Loop 2+: Referencia al KeypadFocus para salir antes del teletransporte")]
    [SerializeField] private KeypadFocus keypadFocus;

    private bool doorGot = false;
    private bool codeRequired = false;
    private bool firstThoughtShown = false;

    public bool DoorGot => doorGot;
    public event Action OnDoorOpened;

    // Llamado por el Keypad del asset cuando el código es correcto.
    public void UnlockByCode()
    {
        if (doorGot) return;
        doorGot = true;

        if (keypadFocus != null) keypadFocus.ForceExitImmediate();

        HideUI();
        OnDoorOpened?.Invoke();
    }

    protected override void OnInteract()
    {
        if (doorGot) return;

        if (codeRequired)
        {
            if (!firstThoughtShown)
            {
                firstThoughtShown = true;
                //LevelManager.Instance.ShowHint(firstAttemptThought, 4f);
            }
            return;
        }

        doorGot = true;
        HideUI();
        OnDoorOpened?.Invoke();
    }

    // ── IResettable ──────────────────────────────────────────────────────────
    public void ResetObject()
    {
        doorGot = false;
        firstThoughtShown = false;
        HideUI();
    }

    // ── ILoopAware ───────────────────────────────────────────────────────────
    public void OnLoopChanged(int loopNumber)
    {
        codeRequired = loopNumber >= 2;
    }
}
