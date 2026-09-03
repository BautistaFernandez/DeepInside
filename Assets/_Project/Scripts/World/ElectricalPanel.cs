using System.Collections.Generic;
using UnityEngine;

public class ElectricalPanel : InteractableObject, IResettable, ILoopAware
{
    [SerializeField] private List<Transform> switches;
    [SerializeField] private AudioSource clickSound;
    [SerializeField] private AudioSource panelHumSound;

    private bool switchesOn = false;
    private bool locked = false;

    private void Start()
    {
        clickSound.Stop();
        SetSwitchesDown();
    }

    protected override void Update()
    {
        base.Update();

        if (!switchesOn)
            SetSwitchesDown();
    }

    protected override void OnInteract()
    {
        if (switchesOn) return;

        if (locked)
        {
            LevelManager.Instance.ShowHint("Las térmicas no responden... Creo que dejé una linterna en la estantería al lado de la mesa", 7f);
            return;
        }

        clickSound.Play();
        switchesOn = true;

        foreach (Transform sw in switches)
            sw.rotation = Quaternion.Euler(0f, 0f, 0f);

        if (panelHumSound != null) panelHumSound.Stop();

        LevelManager.Instance.RestorePower();
        HideUI();
    }

    private void SetSwitchesDown()
    {
        foreach (Transform sw in switches)
            sw.rotation = Quaternion.Euler(-90f, 0f, 0f);
    }

    // ── IResettable ──────────────────────────────────────────────────────────
    public void ResetObject()
    {
        switchesOn = false;
        SetSwitchesDown();   // los switches vuelven visualmente a "down"
        HideUI();

        if (panelHumSound != null && !panelHumSound.isPlaying)
            panelHumSound.Play();
    }

    // ── ILoopAware ───────────────────────────────────────────────────────────
    public void OnLoopChanged(int loopNumber)
    {
        locked = loopNumber >= 2;
    }
}
