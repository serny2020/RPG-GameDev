using System;
using UnityEngine;

[Serializable]
public class Inventory_Item
{
    private string itemId;
    public Item_DataSO itemData;
    public int stackSize = 1;

    public ItemModifier[] modifiers { get; private set; }
    public ItemEffect_DataSO itemEffect;

    public Inventory_Item(Item_DataSO itemData)
    {
        itemEffect = itemData.itemEffect; // used for consumable item effect
        this.itemData = itemData; // class constructor holds the data
        modifiers = EquipmentData()?.modifiers; // get modifier, ready to get equipped by player

        itemId = itemData.itemName + " - " +
                 Guid.NewGuid(); // assign item append with unique item id to distinguish if name is same
        // for trinket modifier, since there are two, if name collide, code without id will remove twice the modifier value for single click in ui
        // since RemoveModifier calls RemoveAll
    }

    // method to add modifiers to corresponding player properties 
    public void AddModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            var statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.AddModifier(mod.value, itemId);
        }
    }

    // method to remove corresponding modifiers from player
    public void RemoveModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            var statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.RemoveModifier(itemId); // add to player's modifier list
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

    // method to subscribe player to trigger event on player for special item effect
    public void AddItemEffect(Player player)
    {
        itemEffect?.Subscribe(player);
    }

    // method to unsubscribe item for free up memory (scriptable object stores reference, so clean up is safe)
    public void RemoveItemEffect()
    {
        itemEffect?.Unsubscribe();
    }
}