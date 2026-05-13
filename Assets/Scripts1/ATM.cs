using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

public class ATM : MonoBehaviour
{
    [Header("UI References")]
    public GameObject atmScreen; 

    [Header("Settings")]
    public UnityEvent myaction;

    private MyControls inputactions;
    private bool isPlayerNearby = false;

    private void Awake()
    {
        inputactions = new MyControls();
    }

    private void OnEnable()
    {
        inputactions.Player.Enable();
    }

    private void OnDisable()
    {
        inputactions.Player.Disable();
    }

    private void Start()
    {
        
        if (atmScreen != null)
        {
            atmScreen.SetActive(false);
        }
    }

    private void Update()
    {
        
        if (isPlayerNearby && inputactions.Player.ActionKey.WasPerformedThisFrame())
        {
            myaction.Invoke();
            Debug.Log("ATM Activated!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isPlayerNearby = true;

            
            if (atmScreen != null)
            {
                atmScreen.SetActive(true);
            }

            Debug.Log("Player entered ATM zone");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isPlayerNearby = false;

          
            if (atmScreen != null)
            {
                atmScreen.SetActive(false);
            }

            Debug.Log("Player left ATM zone");
        }
    }
}