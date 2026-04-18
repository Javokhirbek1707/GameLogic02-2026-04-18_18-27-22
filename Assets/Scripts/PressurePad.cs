using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressurePad : MonoBehaviour
{
    public GameObject[] targets;
    public bool isActivated;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Pad"))
        {
            isActivated = true;
            foreach(GameObject target in targets)
            {
                Debug.Log("Unlocked Targets");
                if(other.gameObject.CompareTag("Pad"))
                {
                    if(target.TryGetComponent<IInteractable>(out IInteractable interactable))
                    {
                        interactable.Activate(isActivated);
                    }
                }
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Pad"))
        {
            isActivated = false;
            foreach (GameObject target in targets)
            {
                Debug.Log("Locked Targets");
                if (other.gameObject.CompareTag("Pad"))
                {
                    if (target.TryGetComponent<IInteractable>(out IInteractable interactable))
                    {
                        interactable.Activate(isActivated);
                    }
                }
            }
        }
    }
}
