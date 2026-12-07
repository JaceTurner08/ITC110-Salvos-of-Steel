using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [Header("Scene Settings")]
    public string mainMenuSceneName = "MainMenu";

    private bool gameOver = false;
    private int winningPlayer = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
    }

    public void PlayerDestroyed(int destroyedPlayer)
    {
        if (gameOver)
            return;

        gameOver = true;

        winningPlayer = destroyedPlayer == 1 ? 2 : 1;

        Debug.Log("PLAYER " + winningPlayer + " WINS!");

        Time.timeScale = 0f;
    }

    private void OnGUI()
    {
        if (!gameOver)
            return;

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 42;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.yellow;

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 22;
        buttonStyle.fontStyle = FontStyle.Bold;

        float centerX = Screen.width / 2f;
        float centerY = Screen.height / 2f;

        GUI.Box(
            new Rect(centerX - 250, centerY - 150, 500, 300),
            ""
        );

        GUI.Label(
            new Rect(centerX - 240, centerY - 125, 480, 70),
            "PLAYER " + winningPlayer + " WINS!",
            titleStyle
        );

        if (GUI.Button(
            new Rect(centerX - 150, centerY - 20, 300, 55),
            "RETRY",
            buttonStyle))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }

        if (GUI.Button(
            new Rect(centerX - 150, centerY + 55, 300, 55),
            "RETURN TO MENU",
            buttonStyle))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }
    }
}
