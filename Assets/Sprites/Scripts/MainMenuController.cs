using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // This runs when the Play button is clicked
    public void PlayGame()
    {
        // This tells Unity to load the next scene in your project queue
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // This runs when the Exit button is clicked
    public void ExitGame()
    {
        // This puts a note in your console log to prove the button works
        Debug.Log("Exit button pressed. Closing game...");

        // This closes the final built game application
        Application.Quit();
    }
}
