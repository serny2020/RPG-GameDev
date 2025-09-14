using System.Collections.Generic;
using UnityEngine;

// class that represents data structure to hold inventory items
public class Inventory_Base : MonoBehaviour
{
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
        itemList.Add(itemToAdd);
    }
}