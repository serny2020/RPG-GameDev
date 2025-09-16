using System;
using UnityEngine;

[Serializable]
public class Inventory_Item
{
    public Item_DataSO itemData;
    public int stackSize = 1;

    public ItemModifier[] modifiers { get; private set; }

    public Inventory_Item(Item_DataSO itemData)
    {
        this.itemData = itemData; // class constructor holds the data
        modifiers = EquipmentData()?.modifiers; // get modifier, ready to get equipped by player
    }

    // method to add modifiers to corresponding player properties 
    public void AddModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            var statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.AddModifier(mod.value, itemData.itemName);
        }
    }

    // method to remove corresponding modifiers from player
    public void RemoveModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            var statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.RemoveModifier(itemData.itemName); // add to player's modifier list
        }
    }

    // used to get cast item data to equipment data 
    private Equipment_DataSO EquipmentData()
    {
        if (itemData is Equipment_DataSO equipment)
            return equipment;

        return null;
    }

    // stack similar items 
    public bool CanAddStack()
    {
        return stackSize < itemData.maxStackSize;
    }

    public void AddStack()
    {
        stackSize++;
    }

    public void RemoveStack()
    {
        stackSize--;
    }
}