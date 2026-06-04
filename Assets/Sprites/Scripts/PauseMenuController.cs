using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // Added to support your project configuration

public class PauseMenuController : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject pauseMenuPanel;

    private bool isPaused = false;

    void Update()
    {
        // New Input System check for the Escape key
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f; // Unfreezes FixedUpdate and physics calculations
        AudioListener.pause = false;
        isPaused = false;
    }

    void PauseGame()
    {
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f; // Freezes FixedUpdate and physics calculations
        AudioListener.pause = true;
        isPaused = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
