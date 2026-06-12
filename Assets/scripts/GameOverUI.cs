using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    private static GameOverUI instance;
    private bool visible;
    private GUIStyle retryStyle;
    private GUIStyle titleStyle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateForGameScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.buildIndex != 1 && !scene.name.Contains("GameScene"))
        {
            return;
        }

        if (FindFirstObjectByType<GameOverUI>() != null)
        {
            return;
        }

        GameObject uiObject = new GameObject("GameOverUI");
        instance = uiObject.AddComponent<GameOverUI>();
    }

    public static void Show()
    {
        if (instance == null)
        {
            GameObject uiObject = new GameObject("GameOverUI");
            instance = uiObject.AddComponent<GameOverUI>();
        }

        instance.visible = true;
        Time.timeScale = 1f;
    }

    void OnGUI()
    {
        if (!visible)
        {
            return;
        }

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 42,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white }
            };
        }

        if (retryStyle == null)
        {
            retryStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 32,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
        }

        float titleWidth = 320f;
        float titleHeight = 60f;
        float titleX = (Screen.width - titleWidth) * 0.5f;
        float titleY = Screen.height * 0.32f;
        GUI.Label(new Rect(titleX, titleY, titleWidth, titleHeight), "GAME OVER", titleStyle);

        float buttonWidth = 220f;
        float buttonHeight = 64f;
        float buttonX = (Screen.width - buttonWidth) * 0.5f;
        float buttonY = Screen.height * 0.48f;

        GUI.backgroundColor = new Color(0.95f, 0.55f, 0.15f);
        if (GUI.Button(new Rect(buttonX, buttonY, buttonWidth, buttonHeight), "RETRY", retryStyle))
        {
            Restart();
        }
        GUI.backgroundColor = Color.white;
    }

    private static void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
