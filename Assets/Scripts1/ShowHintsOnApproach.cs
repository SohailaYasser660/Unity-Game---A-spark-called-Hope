using UnityEngine;

public class ShowHintsOnApproach : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject promptPanel; // UI that says "Press E to show hints"
    public GameObject hintsPanel; // The actual hints content

    [Header("Settings")]
    public string playerTag = "Player";
    public KeyCode interactKey = KeyCode.E;

    bool playerInRange = false;

    void Start()
    {
        if (promptPanel) promptPanel.SetActive(false);
        if (hintsPanel) hintsPanel.SetActive(false); //When the game starts, both panels are hidden.
    }

    void Update()
{
    if (playerInRange && Input.GetKeyDown(interactKey))
    {
        if (hintsPanel != null)
        {
            // toggle hints panel
            bool newState = !hintsPanel.activeSelf;
            hintsPanel.SetActive(newState);

            // hide the prompt when opening hints
            if (newState && promptPanel != null)
                promptPanel.SetActive(false);
        }
    }
}

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger" + other.name);

        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (promptPanel != null) {
                promptPanel.SetActive(true); // Show "Press E" prompt
                
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (promptPanel != null) promptPanel.SetActive(false);

            // optional: hide hints when you walk away
            if (hintsPanel != null) hintsPanel.SetActive(false);
        }
    }
}