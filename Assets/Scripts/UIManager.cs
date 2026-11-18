using UnityEngine;

public class UIManager : MonoBehaviour
{
    private string dialogueSpeaker = "GATE AGENT";
    private string dialogueText = "";
    private bool dialogueVisible;
    private bool playerNearby;
    private Transform dialogueAnchor;
    private float dialogueTimeRemaining;

    private int currentDay = 1;
    private int repetitionCount;
    private bool memoryEnabled;

    private Texture2D whiteTexture;
    private GUIStyle statusTitleStyle;
    private GUIStyle statusInfoStyle;
    private GUIStyle controlsStyle;
    private GUIStyle promptStyle;
    private GUIStyle bubbleTitleStyle;
    private GUIStyle bubbleBodyStyle;

    private void OnDestroy()
    {
        if (whiteTexture != null)
            Destroy(whiteTexture);
    }

    public void ShowCharacterDialogue(Transform speaker, string speakerName, string message, float duration)
    {
        dialogueAnchor = speaker;
        dialogueSpeaker = speakerName;
        dialogueText = message;
        dialogueVisible = true;
        dialogueTimeRemaining = duration;
    }

    public void HideDialogue()
    {
        dialogueVisible = false;
    }

    private void Update()
    {
        if (!dialogueVisible || dialogueTimeRemaining <= 0f)
            return;

        dialogueTimeRemaining -= Time.unscaledDeltaTime;
        if (dialogueTimeRemaining <= 0f)
            dialogueVisible = false;
    }

    public void SetInteractionPrompt(bool visible)
    {
        playerNearby = visible;
    }

    public void UpdateStatus(int day, int count, bool remembersPlayer)
    {
        currentDay = day;
        repetitionCount = count;
        memoryEnabled = remembersPlayer;
    }

    private void EnsureStyles()
    {
        if (whiteTexture == null)
        {
            whiteTexture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            whiteTexture.SetPixel(0, 0, Color.white);
            whiteTexture.Apply();
        }

        if (statusTitleStyle != null)
            return;

        int baseSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height / 26f), 12, 19);

        statusTitleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = baseSize,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft
        };

        statusInfoStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Max(11, baseSize - 2),
            alignment = TextAnchor.MiddleLeft
        };

        controlsStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Max(10, baseSize - 3),
            alignment = TextAnchor.MiddleLeft
        };

        promptStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Max(12, baseSize - 1),
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };

        bubbleTitleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Clamp(baseSize, 13, 18),
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft
        };

        bubbleBodyStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Max(12, baseSize - 2),
            alignment = TextAnchor.UpperLeft,
            wordWrap = true
        };
    }

    private void DrawPanel(Rect rect, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, whiteTexture);
        GUI.color = previous;
    }

    private void OnGUI()
    {
        EnsureStyles();

        Color panelColor = new Color(0.055f, 0.075f, 0.11f, 0.94f);
        Color textColor = new Color(0.94f, 0.97f, 1f, 1f);
        Color accentColor = memoryEnabled
            ? new Color(0.20f, 0.83f, 0.76f, 1f)
            : new Color(0.94f, 0.72f, 0.35f, 1f);

        statusTitleStyle.normal.textColor = textColor;
        statusInfoStyle.normal.textColor = new Color(0.79f, 0.85f, 0.92f, 1f);
        controlsStyle.normal.textColor = new Color(0.83f, 0.88f, 0.95f, 1f);
        promptStyle.normal.textColor = Color.white;
        bubbleTitleStyle.normal.textColor = dialogueSpeaker == "OMAR"
            ? new Color(0.06f, 0.47f, 0.47f, 1f)
            : new Color(0.12f, 0.22f, 0.33f, 1f);
        bubbleBodyStyle.normal.textColor = new Color(0.10f, 0.13f, 0.17f, 1f);

        float margin = Mathf.Clamp(Screen.width * 0.02f, 10f, 18f);

        // Compact status card: mode first, then day and repeat count.
        Rect statusRect = new Rect(margin, margin, Mathf.Min(270f, Screen.width - margin * 2f), 68f);
        DrawPanel(statusRect, panelColor);
        DrawPanel(new Rect(statusRect.x, statusRect.y, 4f, statusRect.height), accentColor);
        GUI.Label(
            new Rect(statusRect.x + 13f, statusRect.y + 5f, statusRect.width - 22f, 27f),
            "VERSION " + (memoryEnabled ? "B - MEMORY" : "A - NO MEMORY"),
            statusTitleStyle
        );
        GUI.Label(
            new Rect(statusRect.x + 13f, statusRect.y + 34f, statusRect.width - 22f, 25f),
            "Day " + currentDay + "     Repeats: " + repetitionCount,
            statusInfoStyle
        );

        // Keep controls in a single readable line along the bottom edge.
        float controlsWidth = Mathf.Min(430f, Screen.width - margin * 2f);
        Rect controlsRect = new Rect(margin, Screen.height - margin - 40f, controlsWidth, 40f);
        DrawPanel(controlsRect, panelColor);
        GUI.Label(
            new Rect(controlsRect.x + 12f, controlsRect.y, controlsRect.width - 20f, controlsRect.height),
            "WASD Move   E Talk   1 Intro   F1/F2 Version   N Next day",
            controlsStyle
        );

        if (playerNearby && !dialogueVisible)
        {
            Rect promptRect = new Rect(
                Screen.width / 2f - 100f,
                Screen.height - margin - 91f,
                200f,
                38f
            );
            DrawPanel(promptRect, new Color(0.055f, 0.075f, 0.11f, 0.88f));
            GUI.Label(promptRect, "E  -  TALK TO GATE AGENT", promptStyle);
        }

        DrawSpeechBubble(margin);
    }

    private void DrawSpeechBubble(float margin)
    {
        if (!dialogueVisible || dialogueAnchor == null)
            return;

        Camera camera = Camera.main;
        if (camera == null)
            return;

        Vector3 screenPosition = camera.WorldToScreenPoint(dialogueAnchor.position);
        if (screenPosition.z < 0f)
            return;

        float width = Mathf.Min(250f, Screen.width - margin * 2f);
        const float height = 92f;
        float anchorX = screenPosition.x;
        float anchorY = Screen.height - screenPosition.y;
        bool isOmar = dialogueSpeaker == "OMAR";

        float x = isOmar ? anchorX - width - 24f : anchorX + 24f;
        if (x + width > Screen.width - margin)
            x = anchorX - width - 24f;
        if (x < margin)
            x = anchorX + 24f;
        x = Mathf.Clamp(x, margin, Screen.width - margin - width);

        float y = Mathf.Clamp(anchorY - height - 24f, margin + 78f, Screen.height - height - 58f);
        Rect bubbleRect = new Rect(x, y, width, height);
        Color accent = isOmar
            ? new Color(0.12f, 0.67f, 0.62f, 1f)
            : new Color(0.25f, 0.39f, 0.55f, 1f);

        float tailX = isOmar ? bubbleRect.xMax - 18f : bubbleRect.x + 18f;
        float tailHeight = Mathf.Clamp(anchorY - bubbleRect.yMax - 3f, 0f, 24f);
        if (tailHeight > 0f)
            DrawPanel(new Rect(tailX, bubbleRect.yMax, 3f, tailHeight), accent);

        DrawPanel(bubbleRect, new Color(0.96f, 0.95f, 0.89f, 0.98f));
        DrawPanel(new Rect(bubbleRect.x, bubbleRect.y, 4f, bubbleRect.height), accent);

        GUI.Label(
            new Rect(bubbleRect.x + 12f, bubbleRect.y + 6f, bubbleRect.width - 22f, 22f),
            dialogueSpeaker,
            bubbleTitleStyle
        );
        GUI.Label(
            new Rect(bubbleRect.x + 12f, bubbleRect.y + 31f, bubbleRect.width - 22f, 54f),
            dialogueText,
            bubbleBodyStyle
        );
    }
}
