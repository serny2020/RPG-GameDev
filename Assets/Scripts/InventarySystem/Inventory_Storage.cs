using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// class holding the actual objects of each item for storage in memory 
// responsible for moving item between player's inventory and storage 
public class Inventory_Storage : Inventory_Base
{
    public List<Inventory_Item>
        materialStash; // used for storing material items in memory (each element in list means its stash stack of that item)

    public Inventory_Player playerInventory { get; private set; }

    public bool CanCraftItem(Inventory_Item itemToCraft)
    {
        return HasEnoughMaterials(itemToCraft) && playerInventory.CanAddItem(itemToCraft);
    }

    // method to update items used to craft
    public void CraftItem(Inventory_Item itemToCraft)
    {
        ConsumeMaterials(itemToCraft);
        playerInventory.AddItem(itemToCraft);
    }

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
        materialStash = materialStash.OrderBy(item => item.itemData.name).ToList(); // arrange item in stash by name 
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

    // method to gather all items player currently have
    // according to the recipe of crafting item
    public int GetAvailableAmountOf(Item_DataSO requiredItem)
    {
        var amount = 0;

        foreach (var item in playerInventory.itemList)
            if (item.itemData == requiredItem)
                amount = amount + item.stackSize;

        foreach (var item in itemList)
            if (item.itemData == requiredItem)
                amount = amount + item.stackSize;

        foreach (var item in materialStash)
            if (item.itemData == requiredItem)
                amount = amount + item.stackSize;

        return amount;
    }

    private void ConsumeMaterials(Inventory_Item itemToCraft)
    {
        foreach (var requiredItem in itemToCraft.itemData.craftRecipe)
        {
            var amountToConsume = requiredItem.stackSize;

            // try to consume current stash 
            amountToConsume = amountToConsume - ConsumedMaterialsAmount(playerInventory.itemList, requiredItem);

            if (amountToConsume > 0)
                // move to next stash 
                amountToConsume = amountToConsume - ConsumedMaterialsAmount(itemList, requiredItem);

            if (amountToConsume > 0)
                amountToConsume = amountToConsume - ConsumedMaterialsAmount(materialStash, requiredItem);
        }
    }

    private int ConsumedMaterialsAmount(List<Inventory_Item> itemList, Inventory_Item neededItem)
    {
        var amountNeeded = neededItem.stackSize;
        var consumedAmount = 0;

        // brute force to find item need to be used to craft
        foreach (var item in itemList)
        {
            if (item.itemData != neededItem.itemData)
                continue;

            // amount to remove is the min of current size of stack or required amount 
            var removeAmount = Mathf.Min(item.stackSize, amountNeeded - consumedAmount);
            item.stackSize = item.stackSize - removeAmount; // update item's stack counter
            consumedAmount = consumedAmount + removeAmount; // increase amount to craft

            // remove item if stack size is less than 0
            if (item.stackSize <= 0)
                itemList.Remove(item);

            // already collect enough amount for current crafting, break loop
            if (consumedAmount >= amountNeeded)
                break;
        }

        return consumedAmount; // return amount consumed 
    }

    // check if there are enough material to craft
    private bool HasEnoughMaterials(Inventory_Item itemToCraft)
    {
        // for each item in craft recipe, check if current amount is less than requirement 
        foreach (var requiredMaterial in itemToCraft.itemData.craftRecipe)
            if (GetAvailableAmountOf(requiredMaterial.itemData) < requiredMaterial.stackSize)
                // not enough amount for requirement
                return false;

        return true;
    }
}