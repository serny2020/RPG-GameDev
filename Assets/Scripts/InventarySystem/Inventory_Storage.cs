using System.Collections.Generic;
using UnityEngine;

// class holding the actual objects of each item for storage in memory 
// responsible for moving item between player's inventory and storage 
public class Inventory_Storage : Inventory_Base
{
    public List<Inventory_Item> materialStash; // used for storing material items in memory
    public Inventory_Player playerInventory { get; private set; }

    // method to get the reference to player inventory 
    public void SetInventory(Inventory_Player inventory)
    {
        playerInventory = inventory;
    }

    // method to stack material stack
    public void AddMaterialToStash(Inventory_Item itemToAdd)
    {
        var stackableItem = StackableInStash(itemToAdd);

        // increase stack size if same category is found
        if (stackableItem != null)
        {
            stackableItem.AddStack();
        }
        else
        {
            // if no new category is found or current stack size reach its limit
            // create a new category
            // so there can be duplicate material in the list (reached stack limit will create a new material)
            var newItemToAdd = new Inventory_Item(itemToAdd.itemData);
            materialStash.Add(newItemToAdd);
        }

        TriggerUpdateUI(); // update material ui
        // materialStash = materialStash.OrderBy(item => item.itemData.name).ToList();
    }

    // method tried to find if there is already same type of material item in the material inventory
    // same logic as in Inventory_Bas::FindStackable(), but game design is to have a separate list to store material only
    public Inventory_Item StackableInStash(Inventory_Item itemToAdd)
    {
        // tried to find all the same material type in the material inventory list 
        var stackableItems = materialStash.FindAll(item => item.itemData == itemToAdd.itemData);

        foreach (var stackable in stackableItems)
            if (stackable.CanAddStack())
                // if number of current stack is within stack limit, return this type
                return stackable;

        return null;
    }

    // method move item from player to storage
    // transferFullStack is to transfer full stack if control is pressed while transferring items 
    public void FromPlayerToStorage(Inventory_Item item, bool transferFullStack)
    {
        var transferAmount = transferFullStack ? item.stackSize : 1;

        for (var i = 0; i < transferAmount; i++)
            if (CanAddItem(item))
            {
                // here create new instance of object item from scriptable data passed in
                var itemToAdd =
                    new Inventory_Item(item
                        .itemData); // need to create a new instance of item separate from one in player's inventory 

                // this is required for removing individual item from stack, since stack only represented by number, if there is any remines after reducing
                // stack size, no new instance means same reference between storage inventory and player inventory (stack number will be same)
                // move items from player to storage
                // playerInventory.RemoveItem(item);
                playerInventory.RemoveOneItem(item);
                AddItem(itemToAdd);
            }

        TriggerUpdateUI();
    }

    public void FromStorageToPlayer(Inventory_Item item, bool transferFullStack)
    {
        var transferAmount = transferFullStack ? item.stackSize : 1;

        for (var i = 0; i < transferAmount; i++)
            if (playerInventory.CanAddItem(item))
            {
                var itemToAdd = new Inventory_Item(item.itemData);

                // RemoveItem(item);
                RemoveOneItem(item);
                playerInventory.AddItem(itemToAdd);
            }


        TriggerUpdateUI();
    }
}