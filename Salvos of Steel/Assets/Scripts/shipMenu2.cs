using UnityEngine;
using UnityEngine.SceneManagement;

public class shipMenu2 : MonoBehaviour
{
    public void shipSelectBack()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public void ship1Select()
    {
        MatchSetup.Player2Ship = ShipType.Light;
        Debug.Log("P2 selects light ship.");
    }

    public void ship2Select()
    {
        MatchSetup.Player2Ship = ShipType.Medium;
        Debug.Log("P2 selects medium ship.");
    }

    public void ship3Select()
    {
        MatchSetup.Player2Ship = ShipType.Heavy;
        Debug.Log("P2 selects heavy ship.");
    }

    public void shipSelectConfirm()
    {
        Debug.Log("P2 confirmed ship: " + MatchSetup.Player2Ship);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}