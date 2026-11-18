using System.Collections;
using UnityEngine;

public class GAteAgentDialogue : MonoBehaviour
{
    private bool playerNearby = false;
    private bool waitingForIntroduction = false;
    private bool visitComplete;

    private UIManager uiManager;

    private GameManager gameManager;
    private Transform currentPlayer;

    private void Awake()
    {
        uiManager = FindAnyObjectByType<UIManager>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void Update()
    {
        if (!playerNearby || visitComplete)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            TalkToAI();
        }

        if (waitingForIntroduction && Input.GetKeyDown(KeyCode.Alpha1))
        {
            IntroduceOmar();
        }
    }

    private void TalkToAI()
    {
        if (gameManager != null && gameManager.CanRecognizeOmar())
        {
            visitComplete = true;
            waitingForIntroduction = false;
            gameManager.GrantReturningAccess();
            uiManager.ShowCharacterDialogue(
                transform,
                "GATE AGENT",
                "Welcome back, Omar. The gate is opening.",
                4.5f
            );
            return;
        }

        waitingForIntroduction = true;

        uiManager.ShowCharacterDialogue(
            transform,
            "GATE AGENT",
            "I don't recognize you. Please introduce yourself. Press 1.",
            0f
        );
    }

    private void IntroduceOmar()
    {
        visitComplete = true;
        waitingForIntroduction = false;

        if (gameManager != null)
            gameManager.RegisterIntroduction();

        uiManager.ShowCharacterDialogue(
            currentPlayer,
            "OMAR",
            "I'm Omar. I live here.",
            1.4f
        );
        StartCoroutine(ShowAgentResponse(gameManager != null && gameManager.memoryEnabled));
    }

    private IEnumerator ShowAgentResponse(bool memoryEnabled)
    {
        yield return new WaitForSecondsRealtime(1.4f);

        if (!playerNearby)
            yield break;

        string response = memoryEnabled
            ? "Identity confirmed. The gate is opening."
            : "Thank you for introducing yourself. Please proceed.";

        uiManager.ShowCharacterDialogue(transform, "GATE AGENT", response, 4.5f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            currentPlayer = other.transform;
            uiManager.SetInteractionPrompt(true);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !playerNearby)
        {
            playerNearby = true;
            currentPlayer = other.transform;
            uiManager.SetInteractionPrompt(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            waitingForIntroduction = false;
            currentPlayer = null;

            uiManager.SetInteractionPrompt(false);
            uiManager.HideDialogue();
        }
    }

    public void ResetForNewDay()
    {
        StopAllCoroutines();
        waitingForIntroduction = false;
        visitComplete = false;
        uiManager.HideDialogue();
        uiManager.SetInteractionPrompt(playerNearby);
    }
}
