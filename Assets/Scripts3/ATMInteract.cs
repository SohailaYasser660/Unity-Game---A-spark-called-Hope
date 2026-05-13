using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ATMInteract : MonoBehaviour
{public GameObject puzzlePanel;
    public Transform player;
    public float triggerDistance = 3f;

    void Update()
    {
        float dist = Vector3.Distance(player.position, transform.position);

        if (dist < triggerDistance)
        {
            puzzlePanel.SetActive(true);
        }
        else
        {
            puzzlePanel.SetActive(false);
        }
    }
   
}


