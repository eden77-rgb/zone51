using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    private GUIStyle titleStyle;
    private GUIStyle buttonStyle;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void OnGUI()
    {
        float panelWidth = Mathf.Min(460f, Screen.width - 32f);
        float panelHeight = 300f;
        Rect panel = new Rect((Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f, panelWidth, panelHeight);

        GUI.color = new Color(0.025f, 0.035f, 0.05f, 0.94f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;

        titleStyle ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 22, 28, 48),
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.86f, 0.91f, 1f) }
        };
        buttonStyle ??= new GUIStyle(GUI.skin.button)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold
        };

        GUI.Label(new Rect(panel.x + 20f, panel.y + 35f, panel.width - 40f, 75f), "ZONE 51", titleStyle);
        GUI.Label(new Rect(panel.x + 20f, panel.y + 108f, panel.width - 40f, 30f),
            "The lights won't keep you safe forever.",
            new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 15 });

        Rect playButton = new Rect(panel.x + 80f, panel.y + 165f, panel.width - 160f, 48f);
        if (GUI.Button(playButton, "PLAY", buttonStyle))
            SceneManager.LoadScene("prototype_main");

        Rect quitButton = new Rect(panel.x + 80f, panel.y + 225f, panel.width - 160f, 40f);
        if (GUI.Button(quitButton, "QUIT", buttonStyle))
            Application.Quit();
    }
}
