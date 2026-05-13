using UnityEngine;
using TMPro;

public class ATMSystem : MonoBehaviour
{
    [Header("UI")]
    public GameObject atmPanel;
    public TMP_InputField pinInput;
    public TextMeshProUGUI messageText;

    [Header("Settings")]
    public string correctPIN = "357";     // Set your PIN here
    public Animator doorAnimator;          // Drag door animator here

    private bool playerInside = false;

    private void Start()
    {
        atmPanel.SetActive(false);
        messageText.text = "";
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            atmPanel.SetActive(true);
            messageText.text = "Enter PIN to open the door";
            pinInput.text = "";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            atmPanel.SetActive(false);
        }
    }

    public void CheckPIN()
    {
        if (pinInput.text == correctPIN)
        {
            messageText.text = "<color=green>Correct PIN — Door opening!</color>";
            doorAnimator.SetBool("isOpen", true);
        }
        else
        {
            messageText.text = "<color=red>Wrong PIN! Try again.</color>";
        }
    }
}
