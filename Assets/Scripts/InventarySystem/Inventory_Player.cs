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
        var inventoryItem = FindItem(item.itemData); // find item from player list of inventory 
        var matchingSlots =
            equipList.FindAll(slot =>
                slot.slotType == item.itemData.itemType); // find corresponding item from equip list

        // if there is a matching category from player list to equip list, 
        // move it from player list to equip list and apply modifer
        foreach (var slot in matchingSlots)
            if (slot.HasItem() == false)
            {
                EquipItem(inventoryItem, slot); // apply modifier to player and remove it from inventory
                return;
            }

        // STEP 2: No empty slots ? Replace first one
        // var slotToReplace = matchingSlots[0];
        // var itemToUneqip = slotToReplace.equipedItem;

        // UnequipItem(itemToUneqip,slotToReplace != null);
        // EquipItem(inventoryItem, slotToReplace);
    }

    // method to add modifier and remove it from inventory 
    // takes itemToEquip from player list and slot from equip list
    // this method assume item from player list and equip list have matching categories 
    private void EquipItem(Inventory_Item itemToEquip, Inventory_EquipmentSlot slot)
    {
        // float savaedHealthPercent = player.health.GetHealthPercent();

        slot.equipedItem = itemToEquip; // assign equip item with data from player list
        slot.equipedItem.AddModifiers(playerStats); // apply modifier to player stats
        // slot.equipedItem.AddItemEffect(player);

        // player.health.SetHealthToPercent(savaedHealthPercent);
        RemoveItem(itemToEquip);
    }
}