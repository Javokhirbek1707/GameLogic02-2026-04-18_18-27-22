using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerReciever : PowerBase
{
    public int requiredPowerLevel;

    public bool isActivated;

    public GameObject[] targets;

    public override void OnCollisionEnter(Collision collision)
    {
        base.OnCollisionEnter(collision);
        if(collision.gameObject.CompareTag("PowerCore"))
        {
            int powerCoreValue = collision.gameObject.GetComponent<PowerCore>().powerLevel;

            if(powerCoreValue == requiredPowerLevel)
            {
                Debug.Log("Sufficent Power");
                isActivated = true;

                foreach(GameObject target in targets)
                {
                    if(target.TryGetComponent<IInteractable>(out IInteractable interactable))
                    {
                        interactable.Activate(isActivated);
                    }
                }
            }
            else if(powerCoreValue >  requiredPowerLevel)
            {
                Debug.Log("Too much power");
            }
            else
            {
                Debug.Log("Insuficent power");
            }
        }
    }

    public override void OnCollisionExit(Collision other)
    {
        base.OnCollisionExit(other);
        if(other.gameObject.CompareTag("PowerCore"))
        {
            isActivated = false;
            foreach (GameObject target in targets)
            {
                if (target.TryGetComponent<IInteractable>(out IInteractable interactable))
                {
                    interactable.Activate(isActivated);
                }
            }
        }
    }
}
