using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    // Reload the current level
    public void Restart()
    {
        // Make sure the game unfreezes
        Time.timeScale = 1f;

        // Reload current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        // Lock cursor again for gameplay
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Load the main menu scene
    public void MainMenu()
    {
        // Reset time scale in case game was paused
        Time.timeScale = 1f;

        // Load main menu scene (make sure the scene name is correct)
        SceneManager.LoadScene("MainMenu");

        // Show cursor in the main menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Quit game (optional)
    public void QuitGame()
    {
        Debug.Log("Quit Game");

        // Only works in build
        Application.Quit();
    }
}