using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Picking up item");
    }

    public void Interact()
    {
        Debug.Log(message:"Iteracting");
    }

    public void Activate(bool isActivated)
    {

    }
}
