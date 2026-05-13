using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pad : MonoBehaviour
{
   public int padId;
   int objectsOnPad = 0;    
   private void OnTriggerEnter(Collider other)
   {
     if(other.gameObject.GetComponent<Pickuppable>() !=null)
     {
        objectsOnPad++;

        if(other.gameObject.GetComponent<Pickuppable>().ReturnBoxId() == padId)
        {
            // Increases the number of CORRECT placements

                ColorPadManager.instance.IncreaseCorrectPlacement();
            } 
         ColorPadManager.instance.IncreasePlacement();  
        }
   }

   private void OnTriggerExit(Collider other)
   {
    if(other.gameObject.GetComponent<Pickuppable>() !=null)
    {
        objectsOnPad--;
            // Decreases the number of placements
            ColorPadManager.instance.DecreasePlacement();

            if (other.gameObject.GetComponent<Pickuppable>().ReturnBoxId() == padId)
    {
        // Decreases the number of placements
        ColorPadManager.instance.DecreaseCorrectPlacement();
        } 
        
  }
 }
}
