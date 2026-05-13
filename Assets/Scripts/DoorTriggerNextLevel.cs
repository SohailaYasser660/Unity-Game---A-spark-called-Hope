using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.SceneManagement;

public class DoorTriggerNextLevel : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            int current = SceneManager.GetActiveScene().buildIndex;
            int next = current + 1;

            if (next >= SceneManager.sceneCountInBuildSettings)
                next = 0; // Main Menu

            SceneManager.LoadScene(next);
        }
    }
}
