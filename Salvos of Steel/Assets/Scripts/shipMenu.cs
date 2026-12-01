using UnityEngine;
using UnityEngine.SceneManagement;

public class shipMenu : MonoBehaviour
{
    public void shipSelectBack()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public void ship1Select()
    {
        MatchSetup.Player1Ship = ShipType.Light;
        Debug.Log("P1 selects light ship.");
    }

    public void ship2Select()
    {
        MatchSetup.Player1Ship = ShipType.Medium;
        Debug.Log("P1 selects medium ship.");
    }

    public void ship3Select()
    {
        MatchSetup.Player1Ship = ShipType.Heavy;
        Debug.Log("P1 selects heavy ship.");
    }

    public void shipSelectConfirm()
    {
        Debug.Log("P1 confirmed ship: " + MatchSetup.Player1Ship);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}