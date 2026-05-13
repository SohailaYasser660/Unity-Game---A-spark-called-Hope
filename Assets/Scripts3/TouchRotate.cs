using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.Android.LowLevel;

public class TouchRotate : MonoBehaviour
{
    public int rotationStep = 90;

    private void OnMouseDown()
    {
       
        {
            transform.Rotate(0f, 0f, rotationStep);
        }
    }
    }



