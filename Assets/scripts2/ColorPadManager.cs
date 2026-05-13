using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class ColorPadManager : MonoBehaviour
{
   public static ColorPadManager instance;
   
   public List<GameObject> pads;
   public List<GameObject> boxes;
   public List<Color> possibleColors;

   public int TotalCorrectPlacementsNeeded;
   public int CurrentCorrectPlacements;
   public int Placements;

   public Text canvasText;
   public UnityEvent completeEvent;


   private void Awake(){

     if (instance == null){
        instance = this ;
     }
     else if(instance != this){
        Destroy(gameObject);
     }
   }
   

    void Start()
    {
        TotalCorrectPlacementsNeeded = pads.Count;
        CurrentCorrectPlacements = 0;
        RandomizeColorList();
        AssignColorsToListObjects(boxes);
        RandomizeColorList();
        AssignColorsToListObjects(pads);
        ShuffleBoxOrder();
    }
    public void IncreasePlacement()
    {  
        Placements++;
        if (Placements == TotalCorrectPlacementsNeeded)
        {
            canvasText.text = CurrentCorrectPlacements.ToString();
        }
        }

    public void DecreasePlacement()
    {
        Placements--;
        
    }

    public void IncreaseCorrectPlacement()
    {
        CurrentCorrectPlacements++;
        
        if (CurrentCorrectPlacements == TotalCorrectPlacementsNeeded)

        {
            Debug.Log(" ALL BOXES ARE PLACED CORRECTLY ");
            completeEvent.Invoke();
        }
        
      
    }

     public void DecreaseCorrectPlacement()
        {
        CurrentCorrectPlacements--;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    void AssignColorsToListObjects(List<GameObject> objects)
    {
        for (int i = 0; i < objects.Count; i ++)
        {
            objects[i].GetComponent<Renderer>().material.color = possibleColors[i];

        }
    }
    void RandomizeColorList()
    { 
        List<Color> tempList = new List<Color>();
         
        for (int i=0 ; i < possibleColors.Count; i++)
        {
           tempList.Add(possibleColors[i]);
        }
        for (int i = 0; i < possibleColors.Count; i++)
        {
            Color tempColor = possibleColors[i];
            int randomIndex = UnityEngine.Random.Range(i, possibleColors.Count);
            possibleColors[i] = possibleColors[randomIndex];
            possibleColors[randomIndex] = tempColor;
        }

    }
    void ShuffleBoxOrder()
    {
        int number = 0;  //box id
        for(int i = 0; i < boxes.Count; i++)
        {
            GameObject temp = boxes[i];
            int randomIndex = UnityEngine.Random.Range(i, boxes.Count);
            boxes[i] = boxes[randomIndex];
            boxes[randomIndex] = temp;

            boxes[i].GetComponent<Pickuppable>().boxId = number;
            pads[i].GetComponent<Pad>().padId = number;
            number ++;
        }
    }
}