using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PowerCore : MonoBehaviour,IInteractable
{
    public bool isPickedUp;
    private Rigidbody _rigidbody;
    public Transform playerPickupTransform;
    public int powerLevel;
    public PowerReciever target;
    private Material powerCoreMaterial;

    private void Start()
    {
        isPickedUp = false;
        _rigidbody = GetComponent<Rigidbody>();
        powerCoreMaterial = GetComponentInChildren<MeshRenderer>().material;
    }

    public void Interact()
    {
        if(!isPickedUp)
        {
            isPickedUp = true;
            _rigidbody.isKinematic = true;

            transform.position = playerPickupTransform.position;
            transform.rotation = playerPickupTransform.rotation;
            transform.SetParent(playerPickupTransform);
        }
        else
        {
            isPickedUp = false;
            _rigidbody.isKinematic = false;
            transform.SetParent(p:null);
        }
    }

    public void Activate(bool isActivated)
    {

    }

    public void ChangeColor()
    {
        Color newEmissionColor;
        if(powerLevel <= 0)
        {
            newEmissionColor = Color.black;
        }
        else if(powerLevel < target.requiredPowerLevel * 0.3f) 
        {
            newEmissionColor = Color.magenta * 2;
        }
        else if (powerLevel < target.requiredPowerLevel * 0.6f)
        {
            newEmissionColor = Color.blue * 2;
        }
        else if (powerLevel < target.requiredPowerLevel)
        {
            newEmissionColor = Color.cyan * 3;
        }
        else if (powerLevel < target.requiredPowerLevel)
        {
            newEmissionColor = Color.green * 5;
        }
        else
        {
            newEmissionColor = Color.red * 10;
        }

        powerCoreMaterial.SetColor(name: "_Emission", newEmissionColor);

    }
}
