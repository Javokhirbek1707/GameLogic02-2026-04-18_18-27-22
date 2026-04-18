using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour,IInteractable
{
    private bool _isOpen;
    private Animator _anim;
    [SerializeField]
    private bool _isLocked;
    [SerializeField]
    private GameObject _doorControlPanel;

    [SerializeField]
    private bool _requiresItem;
    [SerializeField]
    private InventoryManager.AllItems _requiredItems;

    void Start()
    {
        _anim = GetComponent<Animator>();
        if(_isLocked)
        {
            _doorControlPanel.transform.GetChild(0).gameObject.SetActive(true);
            _doorControlPanel.transform.GetChild(1).gameObject.SetActive(false);
        }
        else
        {
            _doorControlPanel.transform.GetChild(0).gameObject.SetActive(false);
            _doorControlPanel.transform.GetChild(1).gameObject.SetActive(true);
        }
    }

   
    public void Interact()
    {
        if(!_isLocked)
        {
            _isOpen = !_isOpen;
            _anim.SetBool(name: "IsOpen", _isOpen);
        }
        else
        {
            if(_requiresItem)
            {
                if(HasItemRequired(_requiredItems))
                {
                    Activate(isActivated: true);
                }
                else
                {
                    Debug.Log("Check Terminal");
                }
            }
            Debug.Log("Door is Locked");
        }
    }
    public void Activate(bool isActivated)
    {
        UnlockDoor(isActivated);
    }
    
    private void UnlockDoor(bool isActivated)
    {
        _isLocked = !isActivated;
        if (_isLocked)
        {
            _doorControlPanel.transform.GetChild(0).gameObject.SetActive(true);
            _doorControlPanel.transform.GetChild(1).gameObject.SetActive(false);
        }
        else
        {
            _doorControlPanel.transform.GetChild(0).gameObject.SetActive(false);
            _doorControlPanel.transform.GetChild(1).gameObject.SetActive(true);
        }
    }

    public bool HasItemRequired(InventoryManager.AllItems itemRequired)
    {
        if(InventoryManager.Instance._inventoryItems.Contains(itemRequired))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
