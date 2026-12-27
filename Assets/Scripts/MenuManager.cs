using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    private void Awake()
    {
        Time.timeScale = 1f;
        BuildMenuUI();
    }

    private void BuildMenuUI()
    {
        GameObject canvasObject = new GameObject("Menu Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Text title = CreateText("Title", canvasObject.transform, font, 72, FontStyle.Bold,
            new Color(0.94f, 0.9f, 0.76f));
        SetRect(title.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(105f, 175f), new Vector2(620f, 120f));
        title.rectTransform.pivot = new Vector2(0f, 0.5f);
        title.text = "ZONE 51";
        title.alignment = TextAnchor.MiddleLeft;

        Button playButton = CreateButton("Play", canvasObject.transform, font, "PLAY", true);
        PositionButton(playButton, new Vector2(120f, 20f));
        playButton.onClick.AddListener(PlayGame);

        Button settingsButton = CreateButton("Settings", canvasObject.transform, font, "SETTINGS", false);
        PositionButton(settingsButton, new Vector2(120f, -70f));

        Button quitButton = CreateButton("Quit", canvasObject.transform, font, "QUIT", true);
        PositionButton(quitButton, new Vector2(120f, -160f));
        quitButton.onClick.AddListener(QuitGame);

        if (EventSystem.current == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            eventSystemObject.transform.SetParent(transform, false);
        }
    }

    private static void PositionButton(Button button, Vector2 position)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        SetRect(rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), position, new Vector2(360f, 74f));
        rect.pivot = new Vector2(0f, 0.5f);
    }

    private static Button CreateButton(string objectName, Transform parent, Font font, string label, bool interactable)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer),
            typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.015f, 0.02f, 0.03f, interactable ? 0.82f : 0.48f);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.interactable = interactable;

        Text text = CreateText("Label", buttonObject.transform, font, 28, FontStyle.Bold,
            interactable ? Color.white : new Color(0.62f, 0.62f, 0.62f));
        SetRect(text.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        return button;
    }

    private static Text CreateText(string objectName, Transform parent, Font font, int fontSize,
        FontStyle style, Color color)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);
        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.color = color;
        text.raycastTarget = false;
        return text;
    }

    private static void SetRect(RectTransform rect, Vector2 min, Vector2 max, Vector2 position, Vector2 size)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void PlayGame()
    {
        SceneManager.LoadScene("prototype_main");
    }

    private static void QuitGame()
    {
        Application.Quit();
    }
}
