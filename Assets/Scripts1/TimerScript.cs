using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class TimerScript : MonoBehaviour
{
    public TMP_Text displayTimeText;
    public GameObject gameOverPanel;
    public UnityEvent gameOverEvent;

    public float currentTime = 5f;//120f;
    private bool gameOverTriggered = false;

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        Time.timeScale = 1; // Ensure game runs normally at start
    }

    void Update()
    {
        if (gameOverTriggered) return;  // Prevent repeated triggers

        currentTime -= Time.deltaTime;
        displayTimeText.text = Mathf.Round(currentTime).ToString() + "s";

        if (currentTime <= 0)
        {
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        gameOverTriggered = true;

        // Freeze the game
        Time.timeScale = 0;

        // Invoke events
        gameOverEvent?.Invoke();

        // Show panel
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Show and unlock mouse
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}