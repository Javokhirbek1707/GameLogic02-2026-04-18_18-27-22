using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public List<AllItems> _inventoryItems = new List<AllItems>();
    
    public enum AllItems
    {
        KeycardA, 
        KeycardB, 
        KeycardC, 
        KeycardD
    }

    private void Awake()
    {
        Instance = this;
    }

    public void AddItems(AllItems item)
    {
        if(!_inventoryItems.Contains(item))
        {
            _inventoryItems.Add(item);
        }
    }
    public void RemoveItems(AllItems item)
    {
        if (!_inventoryItems.Contains(item))
        {
            _inventoryItems.Remove(item);
        }
    }
}
