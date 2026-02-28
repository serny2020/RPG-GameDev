using System;
using System.Collections.Generic;
using UnityEngine;

// class that represents data structure to hold inventory items player picked up
public class Inventory_Base : MonoBehaviour, ISaveable
{
    protected Player player;
    public event Action OnInventoryChange; // listener for any pick up events (UpdateInventorySlots)
    public int maxInventorySize = 10; // max capacity (for merchant's list is set to 30)

    public List<Inventory_Item>
        itemList = new(); // cached inventory item in memory, this can be rendered in either player inventory or equipment

    protected virtual void Awake()
    {
        player = GetComponent<Player>();
    }

    // check if reach the capacity
    // public bool CanAddItem()
    // {
    //     return itemList.Count < maxInventorySize;
    // }

    // combining condition check from Object_itemPickup with the stackable check of current class
    // now this check can be used in both player and storage (on collision or mouse click)
    public bool CanAddItem(Inventory_Item itemToAdd)
    {
        var hasStackable = FindStackable(itemToAdd) != null; // condition check from object_itemPickup
        return hasStackable || itemList.Count < maxInventorySize;
    }

    // method return the category for stacking 
    public Inventory_Item FindStackable(Inventory_Item itemToAdd)
    {
        // find all matching categories
        var stackableItems = itemList.FindAll(item => item.itemData == itemToAdd.itemData);

        // return the first qualified category for stacking
        foreach (var stackableItem in stackableItems)
            if (stackableItem.CanAddStack())
                return stackableItem;

        return null;
    }

    // method improve on AddItem below, for repeatable stack items 
    // by finding all stackable items and pick the first available one to stack
    public void AddItem(Inventory_Item itemToAdd)
    {
        var itemInInventory = FindStackable(itemToAdd); // find all the matching category and get the first valid one

        // stack items
        if (itemInInventory != null)
            itemInInventory.AddStack();
        else
            // create new category if no matching found
            itemList.Add(itemToAdd);

        // update ui
        OnInventoryChange?.Invoke();
    }

    // method add to list
    // public void AddItem(Inventory_Item itemToAdd)
    // {
    //     var itemInInventory = FindItem(itemToAdd.itemData); //find category 
    //
    //     if (itemInInventory != null && itemInInventory.CanAddStack())
    //         itemInInventory.AddStack(); // add to same category stack
    //     else
    //         itemList.Add(itemToAdd); // add to player inventory list
    //     OnInventoryChange?.Invoke(); // notify and update ui inventory list
    // }

    // method to find similar items to stack
    // brute force list of inventory_item object, tried to find if the object referring is the same object 
    public Inventory_Item FindItem(Inventory_Item itemToFind)
    {
        // equality comparision checking if they are the same object (exactly same object)
        return itemList.Find(item => item == itemToFind);
    }

    // remove item when applied modifier to player
    // public void RemoveItem(Inventory_Item itemToRemove)
    // {
    //     // itemList.Remove(FindItem(itemToRemove
    //     // .itemData)); // FindItem gives the first item in the list, not the item clicked, use method to remove item instead 
    //     itemList.Remove(itemToRemove); // remove from player list, directly on the clicked one
    //     OnInventoryChange?.Invoke(); // remove from inventory ui, notify listener to update rendering 
    // }

    // improvement on previous method to remove individual item from stack
    public void RemoveOneItem(Inventory_Item itemToRemove)
    {
        var itemInInventory = itemList.Find(item => item == itemToRemove);

        // remove one item from stack if stack size is greater than 1
        if (itemInInventory.stackSize > 1)
            itemInInventory.RemoveStack();
        else
            itemList.Remove(itemToRemove);


        OnInventoryChange?.Invoke();
    }

    // method to apply effect to player from consumable item
    public void TryUseItem(Inventory_Item itemToUse)
    {
        var consumable = itemList.Find(item => item == itemToUse);

        if (consumable == null)
            return;

        // if (consumable.itemEffect.CanBeUsed() == false)
        if (consumable.itemEffect.CanBeUsed(player) == false)
            // for buff to avoid use more than once in a row
            // other consumable items' CanBeUsed default to be true
            return;

        consumable.itemEffect.ExecuteEffect(); // apply effect to player

        // reduce amount of consumable item
        if (consumable.stackSize > 1)
            consumable.RemoveStack();
        else
            // RemoveItem(consumable);
            RemoveOneItem(consumable);

        // update inventory ui
        OnInventoryChange?.Invoke();
    }

    // method to update all ui subscribed (inventory, equip, character stat) 
    public void TriggerUpdateUI()
    {
        OnInventoryChange?.Invoke();
    }

    // remove the entire stack,
    // used for when player died 
    public void RemoveFullStack(Inventory_Item itemToRemove)
    {
        for (var i = 0; i < itemToRemove.stackSize; i++) RemoveOneItem(itemToRemove);
    }

    // used to find same items in the list
    // function used by quick-access to fetch next stack of items in list
    public Inventory_Item FindSameItem(Inventory_Item itemToFind)
    {
        return itemList.Find(item => item.itemData == itemToFind.itemData);
    }

    // save data from ISaveable
    public virtual void LoadData(GameData data)
    {
    }

    public virtual void SaveData(ref GameData data)
    {
    }
}