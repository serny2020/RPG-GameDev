using System;
using System.Collections.Generic;
using UnityEngine;

// class that represents data structure to hold inventory items player picked up
public class Inventory_Base : MonoBehaviour
{
    public event Action OnInventoryChange; // listener for any pick up events (UpdateInventorySlots)
    public int maxInventorySize = 10; // max capacity

    public List<Inventory_Item>
        itemList = new(); // cached inventory item in memory, this can be rendered in either player inventory or equipment

    protected virtual void Awake()
    {
    }

    // check if reach the capacity
    public bool CanAddItem()
    {
        return itemList.Count < maxInventorySize;
    }

    // method add to list
    public void AddItem(Inventory_Item itemToAdd)
    {
        var itemInInventory = FindItem(itemToAdd.itemData); //find category 

        if (itemInInventory != null && itemInInventory.CanAddStack())
            itemInInventory.AddStack(); // add to same category stack
        else
            itemList.Add(itemToAdd); // add to player inventory list
        OnInventoryChange?.Invoke(); // notify and update ui inventory list
    }

    // method to find similar items to stack
    // brute force list of inventory_item object, tried to find if the object referring is the same object 
    public Inventory_Item FindItem(Item_DataSO itemData)
    {
        // equality comparision if checking they are the same object (exactly same object)
        return itemList.Find(item => item.itemData == itemData);
    }

    // remove item when applied modifier to player
    public void RemoveItem(Inventory_Item itemToRemove)
    {
        itemList.Remove(itemToRemove); // remove from player list
        OnInventoryChange?.Invoke(); // remove from inventory ui, notify listener to update rendering 
    }
}