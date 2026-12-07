using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void playGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex + 1
        );
    }

    public void LevelSelectBack()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex - 1
        );
    }

    public void quitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }

    public void level1Select()
    {
        MatchSetup.SelectedMap = MapType.Map1;

        Debug.Log("Tropical Madness Selected.");

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex + 1
        );
    }

    public void level2Select()
    {
        MatchSetup.SelectedMap = MapType.Map2;

        Debug.Log("Iceberg Quarters Selected.");

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex + 2
        );
    }

    public void level3Select()
    {
        MatchSetup.SelectedMap = MapType.Map3;

        Debug.Log("Wooden Lagoon Selected.");

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex + 3
        );
    }
}
