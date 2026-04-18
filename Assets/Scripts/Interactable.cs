using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    private StarterAssetsInputs _starterAssetsInputs;
    [SerializeField]
    private GameObject _uiContainer;

    private IInteractable _interactable;
    private bool _isInteractable;

    private void Awake()
    {
        _starterAssetsInputs = GameObject.FindWithTag("Player").GetComponent<StarterAssetsInputs>();
        _uiContainer.SetActive(false);
        _interactable = GetComponent<IInteractable>();
        _isInteractable = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _uiContainer.SetActive(true);
            _isInteractable = true;
        }
            
    }

    private void Update()
    {
        if (_isInteractable && _starterAssetsInputs.interact)
        {
            _interactable.Interact();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _uiContainer.SetActive(false);
            _isInteractable = false;
        }
    }
}
