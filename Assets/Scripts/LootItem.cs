using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootItem : MonoBehaviour,IInteractable
{
    [SerializeField]
    private InventoryManager.AllItems _itemTypes;

    public void Interact()
    {
        InventoryManager.Instance.AddItems(_itemTypes);

        Destroy(gameObject);
    }

    public void Activate(bool isActivated)
    {

    }
}
