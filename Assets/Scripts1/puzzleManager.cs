using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class puzzleManager : MonoBehaviour
{
    public GameObject[] puzzlePiecesHolder1;
    public GameObject[] puzzlePiecesHolder2;
    public GameObject[] puzzlePiecesHolder3;
    public UnityEngine.Events.UnityEvent chickenDinner;

    private int purbleCounter;
    private int orangeCounter;
    private int yellowCounter;






    public void Winner()
    {
        if (puzzlePiecesHolder1[0].activeSelf && puzzlePiecesHolder2[1].activeSelf && puzzlePiecesHolder3[2].activeSelf)
        {
            Debug.Log("You Win!");
            chickenDinner.Invoke();
              
        }
    }
            public void PurbleATM()
    {
        purbleCounter++;

        switch (purbleCounter)
        {
            case 0:
                puzzlePiecesHolder1[0].SetActive(true);
                puzzlePiecesHolder1[1].SetActive(false);
                puzzlePiecesHolder1[2].SetActive(false);
                break;

                case 1:
                puzzlePiecesHolder1[0].SetActive(false);
                puzzlePiecesHolder1[1].SetActive(true);
                puzzlePiecesHolder1[2].SetActive(false);
                break;

                case 2:
                puzzlePiecesHolder1[0].SetActive(false);
                puzzlePiecesHolder1[1].SetActive(false);
                puzzlePiecesHolder1[2].SetActive(true);
                break;

            case 3:
                puzzlePiecesHolder1[0].SetActive(true);
                puzzlePiecesHolder1[1].SetActive(false);
                puzzlePiecesHolder1[2].SetActive(false);

                purbleCounter=0;
                break;

            default:
                break;
        }
    }
    public void OrangeATM()
    {
        orangeCounter++;

        switch (orangeCounter)
        {
            case 0:
                puzzlePiecesHolder2[0].SetActive(true);
                puzzlePiecesHolder2[1].SetActive(false);
                puzzlePiecesHolder2[2].SetActive(false);
                break;

            case 1:
                puzzlePiecesHolder2[0].SetActive(false);
                puzzlePiecesHolder2[1].SetActive(true);
                puzzlePiecesHolder2[2].SetActive(false);
                break;

            case 2:
                puzzlePiecesHolder2[0].SetActive(false);
                puzzlePiecesHolder2[1].SetActive(false);
                puzzlePiecesHolder2[2].SetActive(true);
                break;

            case 3:
                puzzlePiecesHolder2[0].SetActive(true);
                puzzlePiecesHolder2[1].SetActive(false);
                puzzlePiecesHolder2[2].SetActive(false);

                orangeCounter = 0;
                break;

            default:
                break;
        }
    }

    public void YellowATM()
    {
        yellowCounter++;

        switch (yellowCounter)
        {
            case 0:
                puzzlePiecesHolder3[0].SetActive(true);
                puzzlePiecesHolder3[1].SetActive(false);
                puzzlePiecesHolder3[2].SetActive(false);
                break;

            case 1:
                puzzlePiecesHolder3[0].SetActive(false);
                puzzlePiecesHolder3[1].SetActive(true);
                puzzlePiecesHolder3[2].SetActive(false);
                break;

            case 2:
                puzzlePiecesHolder3[0].SetActive(false);
                puzzlePiecesHolder3[1].SetActive(false);
                puzzlePiecesHolder3[2].SetActive(true);
                break;

            case 3:
                puzzlePiecesHolder3[0].SetActive(true);
                puzzlePiecesHolder3[1].SetActive(false);
                puzzlePiecesHolder3[2].SetActive(false);

                yellowCounter = 0;
                break;

            default:
                break;
        }
    }

}