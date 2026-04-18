using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleLight : MonoBehaviour, IInteractable
{
    private Material _emissiveMaterial;
    [SerializeField]
    private float _emissivePower = 5f;
    [SerializeField]
    private bool _isOn;

    private void Start()
    {
        _emissiveMaterial = GetComponent<MeshRenderer>().materials[1];

        if( _isOn )
        {
            _emissiveMaterial.SetColor(name:"_EmissionColor", value:Color.white * _emissivePower);
        }
        else
        {
            _emissiveMaterial.SetColor(name: "_EmissionColor", value: Color.black);
        }
    }

    public void Interact()
    {
        _isOn = !_isOn;

        if (_isOn)
        {
            _emissiveMaterial.SetColor(name: "_EmissionColor", value: Color.white * _emissivePower);
        }
        else
        {
            _emissiveMaterial.SetColor(name: "_EmissionColor", value: Color.black);
        }
    }

    public void Activate(bool isActivated)
    {

    }
}
