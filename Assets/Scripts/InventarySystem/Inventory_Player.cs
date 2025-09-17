using System.Collections.Generic;
using UnityEngine;

// class represent the equipped state of inventory for player
public class Inventory_Player : Inventory_Base
{
    private Entity_Stats playerStats;
    public List<Inventory_EquipmentSlot> equipList;

    protected override void Awake()
    {
        base.Awake();
        playerStats = GetComponent<Entity_Stats>(); // get player stats for modifier
    }

    // method to apply modifier and transfer item from inventory list (player list) to equip list 
    public void TryEquipItem(Inventory_Item item)
    {
        var inventoryItem = FindItem(item.itemData); // find item from cached player list in memory
        var matchingSlots =
            equipList.FindAll(slot =>
                slot.slotType == item.itemData.itemType); // find corresponding item from equip list

        // if there is a matching category from player list to equip list, and empty spot
        // move it from player list to equip list and apply modifer
        foreach (var slot in matchingSlots)
            if (slot.HasItem() == false)
            {
                EquipItem(inventoryItem, slot); // apply modifier to player and remove it from inventory
                return;
            }

        // If no empty spot, Replace first one in equip list
        var slotToReplace = matchingSlots[0]; // replace first one in equipped list 
        var itemToUneqip = slotToReplace.equippedItem;

        // swap the first one currently equipped with the one clicked in inventory
        EquipItem(inventoryItem, slotToReplace);
        UnequipItem(itemToUneqip);
    }

    // method to add modifier and remove it from inventory 
    // takes itemToEquip from player list and slot from equip list
    // this method assume item from player list and equip list have matching categories 
    private void EquipItem(Inventory_Item itemToEquip, Inventory_EquipmentSlot slot)
    {
        // float savaedHealthPercent = player.health.GetHealthPercent();

        slot.equippedItem = itemToEquip; // assign equip item with data from player list
        slot.equippedItem.AddModifiers(playerStats); // apply modifier to player stats
        // slot.equipedItem.AddItemEffect(player);

        // player.health.SetHealthToPercent(savaedHealthPercent);
        RemoveItem(itemToEquip);
    }

    // method to unequip by removing item from equip list and add back to inventory list
    public void UnequipItem(Inventory_Item itemToUnequip)
    {
        if (CanAddItem() == false)
        {
            Debug.Log("No space!");
            return;
        }

        // try to find item to remove in cached equip list 
        foreach (var slot in equipList)
            if (slot.equippedItem == itemToUnequip)
            {
                slot.equippedItem =
                    null; // remove current equipped item from equip list, object reference is set to null but still exist in list
                break; // item is found, exit for loop
            }

        itemToUnequip
            .RemoveModifiers(playerStats); // reset player properties to the state before adding item modifier 
        AddItem(itemToUnequip); // add back to item list
    }
}