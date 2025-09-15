using System;
using System.Collections.Generic;
using UnityEngine;

// class that represents data structure to hold inventory items player picked up
public class Inventory_Base : MonoBehaviour
{
    public event Action OnInventoryChanged; // listener for any pick up events (UpdateInventorySlots)
    public int maxInventorySize = 10; // max capacity
    public List<Inventory_Item> itemList = new();

    // check if reach the capacity
    public bool CanAddItem()
    {
        return itemList.Count < maxInventorySize;
    }

    // method add to list
    public void AddItem(Inventory_Item itemToAdd)
    {
        Inventory_Item itemInInventory = FindItem(itemToAdd.itemData); //find category 

        if (itemInInventory != null)
        {
            itemInInventory.AddStack(); // add to same category stack
        }
        else 
            itemList.Add(itemToAdd); // add to player inventory list
        OnInventoryChanged?.Invoke(); // notify and update ui inventory list
    }
    
    // method to find similar items to stack
    public Inventory_Item FindItem(Item_DataSO itemData)
    {
        return itemList.Find(item => item.itemData == itemData && item.CanAddStack());
    }
}