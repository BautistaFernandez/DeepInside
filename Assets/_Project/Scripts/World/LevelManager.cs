using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelManager : MonoBehaviour
{
    // ── SINGLETON ────────────────────────────────────────────────────────────
    public static LevelManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // ── REFERENCIAS DE ESCENA ─────────────────────────────────────────────────
    [Header("Luces")]
    [SerializeField] private List<Light> houseLights;

    [Header("Referencias de scripts")]
    [SerializeField] private DemonInteractions demonInteractions;
    [SerializeField] private KeyInteractions keyInteractions;
    [SerializeField] private Door door;
    [SerializeField] private ElectricalPanel electricalPanel;

    [Header("Demonio")]
    [SerializeField] private Animator demonAnimator;
    [SerializeField] private Transform demonOutside;
    [SerializeField] private GameObject demon;

    [Header("Jugador")]
    [SerializeField] private GameObject player;
    [SerializeField] private Transform playerOutside;
    [SerializeField] private Transform playerInitialSpawn;

    [Header("Pool de hints")]
    [SerializeField] private HintPool hintPool;

    [Header("Objetos de escena")]
    [SerializeField] private GameObject keyGroup;
    [SerializeField] private GameObject key;
    [SerializeField] private GameObject DoorHandle_01;

    [Header("Audio")]
    [SerializeField] private AudioSource ambientSound;
    [SerializeField] private AudioSource scarySound;
    [SerializeField] private AudioController audioController;

    [Header("Escena de victoria (loop 2+)")]
    [SerializeField] private string winSceneName = "EndGame";
    [SerializeField] private float winSceneDelay = 2f;

    private int levelActive = 1;
    private bool demonBed = false;
    private bool openDoor = false;
    private bool runStart = false;

    private GameObject helpText;
    private GameObject deathText;
    private GameObject behindText;

    public bool DemonBed => demonBed;
    public int CurrentLoop => levelActive;

    public event Action<int> OnLoopChanged;

    // ── STRATEGY: estrategias de movimiento del demonio por loop ─────────────
    private Dictionary<int, IDemonMovementStrategy> movementStrategies;

    private IDemonMovementStrategy CurrentStrategy =>
        movementStrategies.TryGetValue(levelActive, out var s)
            ? s
            : movementStrategies[movementStrategies.Count];

    private static readonly Dictionary<int, string> loopIntroHints = new Dictionary<int, string>
    {
        { 1, "Tengo que terminar de estudiar..." },
        { 2, "Qué pasó? No entiendo nada, no quiero perder la cordura" }
    };


    private void Start()
    {
        ambientSound.Stop();
        scarySound.Stop();

        helpText   = GameObject.FindWithTag("helpText");
        deathText  = GameObject.FindWithTag("deathText");
        behindText = GameObject.FindWithTag("behindText");

        InitializeStrategies();
        SubscribeToEvents();

        StartLoop1();
    }

    private void InitializeStrategies()
    {
        movementStrategies = new Dictionary<int, IDemonMovementStrategy>
        {
            { 1, new SlowChaseBehavior(2f) },
            { 2, new FastChaseBehavior(4f) }
        };
    }

    private void SubscribeToEvents()
    {
        demonInteractions.OnDemonSeen  += HandleDemonSeen;
        keyInteractions.OnKeyCollected += HandleKeyCollected;
        door.OnDoorOpened              += HandleDoorOpened;
    }

    private void OnDestroy()
    {
        demonInteractions.OnDemonSeen  -= HandleDemonSeen;
        keyInteractions.OnKeyCollected -= HandleKeyCollected;
        door.OnDoorOpened              -= HandleDoorOpened;
    }

    private void HandleDemonSeen()
    {
        if (levelActive == 1)
        {
            key.SetActive(true);
            hintPool.ShowMessage("¿¿¿¿Qué carajos fue eso???? Tengo que buscar la llave en la mesa para escapar y llamar a la policía", 7f);
            VoicePlayer.Instance.PlayVoice("Voice_04_Policia"); // Voice 04
            audioController.TransitionToTension(); // Transition to tension 01
        }
    }

    private void HandleKeyCollected()
    {
        if (levelActive == 1)
        {
            keyGroup.SetActive(true);
            hintPool.ShowMessage("Tengo que escapar ahora mismo..", 5f);
            VoicePlayer.Instance.PlayVoice("Voice_05_Escapar"); // Voice 05
        }
    }

    private void HandleDoorOpened()
    {
        if (openDoor || runStart) return;

        openDoor = true;
        runStart = true;
        TriggerEndSequence();
    }

    // ── FLUJO LOOP 1 ──────────────────────────────────────────────────────────
    private void StartLoop1()
    {
        levelActive = 1;
        hintPool.ShowMessage(loopIntroHints[1], 5f);
        VoicePlayer.Instance.PlayVoice("Voice_01_Estudiando"); // Voice 01
        Invoke(nameof(CutPower), 10f);
    }

    // Llamado por ElectricalPanel cuando el jugador activa las térmicas (loop 1)
    public void RestorePower()
    {
        foreach (Light light in houseLights)
            light.enabled = true;

        hintPool.ShowMessage("Tengo que volver a estudiar", 8f);
        VoicePlayer.Instance.PlayVoice("Voice_03_Volver"); // Voice 03
        demon.SetActive(true);
        demonBed = true;
    }

    private void CutPower()
    {
        foreach (Light light in houseLights)
            light.enabled = false;

        ambientSound.Play();

        if (levelActive == 1)
        {
            hintPool.ShowMessage("Y este corte de luz? Esta semana pasaron cosas raras", 4f);
            VoicePlayer.Instance.PlayVoice("Voice_02_Luz"); // Voice 02
        }
        else
        {
            StartCoroutine(SequenceMessage());
        }
    }

    // Método para disparar el corte de luz sin esperar el Invoke del Start.
    public void ForceCutPower()
    {
        CancelInvoke(nameof(CutPower));
        CutPower();
    }

    public void ShowHint(string msg, float duration) => hintPool.ShowMessage(msg, duration);

    private void TriggerEndSequence()
    {
        if (levelActive == 1)
        {
            demon.SetActive(true);
            ambientSound.Stop();
            demon.transform.SetPositionAndRotation(
                demonOutside.position,
                demonOutside.rotation * Quaternion.Euler(0f, 90f, 0f)
            );

            player.transform.position = playerOutside.position;

            scarySound.Play();
            demonAnimator.enabled = true;
            demonAnimator.Rebind();
            demonAnimator.Update(0f);

            StartCoroutine(DemonRun());
        }
        else
        {
            StartCoroutine(WinScene());
        }
    }

    private IEnumerator WinScene()
    {
        yield return new WaitForSeconds(winSceneDelay);
        SceneManager.LoadScene(winSceneName);
    }

    private IEnumerator DemonRun()
    {
        yield return new WaitForSeconds(3f);

        while (Vector3.Distance(demon.transform.position, player.transform.position) > 1.5f)
        {
            CurrentStrategy.Move(demon.transform, player.transform, Time.deltaTime);
            yield return null;
        }

        levelActive++;
        ResetLoop();
    }

    IEnumerator SequenceMessage()
    {
        // audioController.TransitionToTension(); // Transition to tension 02
        hintPool.ShowMessage("Que era esa cosa del fondo? Y por que las luces se volvieron locas? Necesito ayuda", 5f);
        yield return new WaitForSeconds(5f);
        hintPool.ShowMessage("Debo activar el panel electrico", 3f);
    }

    // ── RESET DEL LOOP ────────────────────────────────────────────────────────
    private void ResetLoop()
    {
        if (playerInitialSpawn != null)
            player.transform.position = playerInitialSpawn.position;

        StopAllCoroutines();
        CancelInvoke();

        demonBed = false;
        openDoor = false;
        runStart = false;

        // ── INTERFACE: IResettable ────────────────────────────────────────────
        IResettable[] resettables = { demonInteractions, keyInteractions, door, electricalPanel };
        foreach (IResettable r in resettables)
            r.ResetObject();

        demon.SetActive(false);

        if (key != null) key.SetActive(false);
        if (keyGroup != null) keyGroup.SetActive(false);
        if (DoorHandle_01 != null) DoorHandle_01.SetActive(false);

        foreach (Light light in houseLights)
            light.enabled = true;

        ambientSound.Stop();
        scarySound.Stop();

        if (loopIntroHints.TryGetValue(levelActive, out string msg))
        {
            hintPool.ShowMessage(msg, 6f);
            if (levelActive == 2)
                VoicePlayer.Instance.PlayVoice("Voice_06_Quepaso"); // Voice 06
                audioController.TransitionToExploration(); // Transition to exploration 01
        }

        OnLoopChanged?.Invoke(levelActive);

        // ── INTERFACE: ILoopAware ─────────────────────────────────────────────
        ILoopAware[] loopAwares = { demonInteractions, electricalPanel, door };
        foreach (ILoopAware l in loopAwares)
            l.OnLoopChanged(levelActive);

        if (levelActive == 1)
            Invoke(nameof(CutPower), 10f);

        if (levelActive > 1)
        {
            helpText?.SetActive(true);
            deathText?.SetActive(true);
            behindText?.SetActive(true);
        }
    }
}
