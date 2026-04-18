using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Terminal : MonoBehaviour,IInteractable
{
    public GameObject[] targets;

    public bool isActivated;
    [SerializeField]
    private int terminalFloorIndex;

    public void Interact()
    {
        foreach (var target in targets)
        {
            if(target.TryGetComponent<IInteractable>(out IInteractable interactable))
            {
                interactable.Activate(isActivated);
                if(target.TryGetComponent<Elevator>(out  Elevator elevator))
                {
                    elevator.ChooseFloor(terminalFloorIndex);
                }
            }
        }
    }

    public void Activate(bool isActivated)
    {
        this.isActivated = isActivated;
    }
}
