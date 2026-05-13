using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameControl : MonoBehaviour
{
    public bool youWin = false;
    public Transform[] pictures;
    public GameObject winPanel;

    void Start()
    {
        RestartPuzzle();
    }

    void Update()
    {
        if (!youWin)
        {
            if (Input.GetMouseButtonDown(0))
            {
                PointerEventData pointerData = new PointerEventData(EventSystem.current);
                pointerData.position = Input.mousePosition;

                List<RaycastResult> results = new List<RaycastResult>();
                EventSystem.current.RaycastAll(pointerData, results);

                foreach (RaycastResult result in results)
                {
                    foreach (Transform pic in pictures)
                    {
                        if (result.gameObject == pic.gameObject)
                        {
                            pic.Rotate(0, 0, 90);
                            Debug.Log("Rotated: " + pic.name);
                            break;
                        }
                    }
                }
            }

            if (IsAligned(pictures[0]) &&
                IsAligned(pictures[1]) &&
                IsAligned(pictures[2]) &&
                IsAligned(pictures[3]))
            {
                youWin = true;
                winPanel.SetActive(true);
            }
        }
    }

    bool IsAligned(Transform pic)
    {
        float z = pic.localEulerAngles.z;
        z = Mathf.Round(z % 360);
        return (z == 0f);
    }

    public void RestartPuzzle()
    {
        youWin = false;
        winPanel.SetActive(false);

        foreach (Transform pic in pictures)
        {
            int randomRotation = Random.Range(0, 4) * 90;
            pic.localRotation = Quaternion.Euler(0, 0, randomRotation);
        }
    }

    public void CloseATM()
    {
        winPanel.SetActive(false);
    }
}