using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Version")]
    [Tooltip("Version B remembers Omar after his first introduction.")]
    public bool memoryEnabled;

    [Header("Progress")]
    public int currentDay = 1;
    public int timesOmarRepeated;

    [Header("References")]
    public GateController gateController;
    public GAteAgentDialogue gateAgent;
    public UIManager uiManager;
    public Transform omar;

    private Vector3 startingPosition;
    private bool hasIntroducedOmar;
    private bool dayCompleted;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (omar == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                omar = player.transform;
        }

        if (omar != null)
            startingPosition = omar.position;

        if (gateController != null)
            gateController.CloseGate();

        if (gateAgent != null)
            gateAgent.ResetForNewDay();

        RefreshUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
            SetVersion(false);
        else if (Input.GetKeyDown(KeyCode.F2))
            SetVersion(true);

        if (dayCompleted && Input.GetKeyDown(KeyCode.N))
            StartNextDay();
    }

    public bool CanRecognizeOmar()
    {
        return memoryEnabled && hasIntroducedOmar;
    }

    public void RegisterIntroduction()
    {
        if (currentDay > 1)
            timesOmarRepeated++;

        if (memoryEnabled)
            hasIntroducedOmar = true;

        // Both versions grant access after the introduction. Version A simply
        // does not retain the identity, so it asks again on the next visit.
        CompleteDay();
    }

    public void GrantReturningAccess()
    {
        CompleteDay();
    }

    public void SetVersion(bool enableMemory)
    {
        memoryEnabled = enableMemory;
        currentDay = 1;
        timesOmarRepeated = 0;
        hasIntroducedOmar = false;
        dayCompleted = false;

        if (gateController != null)
            gateController.CloseGate();

        if (omar != null)
            omar.position = startingPosition;

        if (gateAgent != null)
            gateAgent.ResetForNewDay();

        RefreshUI();
    }

    private void CompleteDay()
    {
        dayCompleted = true;

        if (gateController != null)
            gateController.OpenGate();

        if (uiManager != null)
            RefreshUI();
    }

    private void StartNextDay()
    {
        currentDay++;
        dayCompleted = false;

        if (gateController != null)
            gateController.CloseGate();

        if (omar != null)
            omar.position = startingPosition;

        if (gateAgent != null)
            gateAgent.ResetForNewDay();

        if (uiManager != null)
        {
            uiManager.HideDialogue();
            uiManager.SetInteractionPrompt(false);
        }

        RefreshUI();
    }

    private void RefreshUI()
    {
        if (uiManager != null)
            uiManager.UpdateStatus(currentDay, timesOmarRepeated, memoryEnabled);
    }
}
