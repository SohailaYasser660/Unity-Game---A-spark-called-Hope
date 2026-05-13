using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    public Transform holdpositon;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * 50f, Color.red);
    CheckForPickup();
    }
    private void CheckForPickup()
{
    RaycastHit hit;
    if(Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, 20f))
    {
        if(Input.GetKey(KeyCode.Mouse0))
        {
            if(hit.transform.gameObject.GetComponent<Pickuppable>())
            {
                //do something
                hit.transform.gameObject.GetComponent<Pickuppable>().SetPickedUpState(holdpositon);
            }
        }
    }

    if(Input.GetKey(KeyCode.Mouse1))
{
    if(hit.transform.GetComponent<Pickuppable>())
    {
        //drop box
         hit.transform.gameObject.GetComponent<Pickuppable>().SetDroppedState();
    }
}

}
}
