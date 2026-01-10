using System;
using System.Collections.Generic;
using UnityEngine;

// class represent the equipped state of inventory for player
public class Inventory_Player : Inventory_Base
{
    // public event Action<int, Inventory_Item> OnQuickSlotUsed; // action event to use item with shortcut key
    public event Action<int> OnQuickSlotUsed; // action event to use item with shortcut key
    public int gold = 10000; // money for trading 

    // private Entity_Stats playerStats;
    // private Player player; // used to get stats and health, now moved to inventory base, moved to inventory_base
    public List<Inventory_EquipmentSlot> equipList;
    public Inventory_Storage storage { get; private set; } // used to access material list 

    [Header("Quick Item Slots")] [SerializeField]
    public Inventory_Item[] quickItems = new Inventory_Item[2]; // items for quick access

    protected override void Awake()
    {
        base.Awake();
        // playerStats = GetComponent<Entity_Stats>(); // get player stats for modifier
        // player = GetComponent<Player>(); // get player stats for modifier, moved to inventory_base
        storage = FindFirstObjectByType<Inventory_Storage>();
    }

    // set current clicked item to be quick access item with event trigger
    public void SetQuickItemInSlot(int slotNumber, Inventory_Item itemToSet)
    {
        quickItems[slotNumber - 1] = itemToSet;
        // OnQuickSlotUsed?.Invoke(slotNumber - 1, itemToSet);
        TriggerUpdateUI();
    }

    // quick access item in slot with shortcut to consume it
    public void TryUseQuickItemInSlot(int passedSlotNumber)
    {
        var slotNumber = passedSlotNumber - 1;
        var itemToUse = quickItems[slotNumber];

        // if no item is found
        if (itemToUse == null)
            return;

        TryUseItem(itemToUse); // use it if found 

        // if current stack is exhausted, load next stack
        if (FindItem(itemToUse) == null) quickItems[slotNumber] = FindSameItem(itemToUse); // fetch next stash (stack) of same items 

        // OnQuickSlotUsed?.Invoke(slotNumber, quickItems[slotNumber]); // consume item in quick access list
        TriggerUpdateUI();
        OnQuickSlotUsed?.Invoke(slotNumber);
    }

    // method to apply modifier and transfer item from inventory list (player list) to equip list 
    public void TryEquipItem(Inventory_Item item)
    {
        var inventoryItem = FindItem(item); // find item from cached player list in memory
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
        // unequip operation must before equip to avoid null ptr for swapping two unique effect item
        // since two unique effect item refer to same scriptable object which set same player reference to null twice
        // inside each unequip operation 
        // consecutive reference assignment of same player object won't cause error but consecutive set to null without
        // any reassignment in between can cause problem
        // slotToReplace != null means current operation is trying to swap
        UnequipItem(itemToUneqip, slotToReplace != null); // unequip the currently equipped of same type
        EquipItem(inventoryItem, slotToReplace); // add new one of same type 
    }

    // method to add modifier and remove it from inventory 
    // takes itemToEquip from player list and slot from equip list
    // this method assume item from player list and equip list have matching categories 
    private void EquipItem(Inventory_Item itemToEquip, Inventory_EquipmentSlot slot)
    {
        var savaedHealthPercent = player.health.GetHealthPercent(); // used to preserve previous health percent

        slot.equippedItem = itemToEquip; // assign equip item with data from player list
        // slot.equippedItem.AddModifiers(playerStats); // apply modifier to player stats
        slot.equippedItem.AddModifiers(player.stats); // apply modifier to player stats
        slot.equippedItem.AddItemEffect(player); // apply special effect item (event object represent the trigger)

        player.health.SetHealthToPercent(savaedHealthPercent); // keeps same percent even equip item increasing health
        // RemoveItem(itemToEquip);
        RemoveOneItem(itemToEquip);
    }

    // method to unequip by removing item from equip list and add back to inventory list
    // replacingItem is for preventing null ptr error if same unique effect item swap causing null ptr error
    // since unique effect item refer to same scriptable object, and we set player to null for each unequip operation 
    public void UnequipItem(Inventory_Item itemToUnequip, bool replacingItem = false)
    {
        // bypass this if swapping
        // otherwise, inventory is full, can't add it
        if (CanAddItem(itemToUnequip) == false && replacingItem == false)
        {
            Debug.Log("No space!");
            return;
        }

        var savedHealthPercent = player.health.GetHealthPercent();

        // try to find item to remove in cached equip list 
        foreach (var slot in equipList)
            if (slot.equippedItem == itemToUnequip)
            {
                slot.equippedItem =
                    null; // remove current equipped item from equip list, object reference is set to null but still exist in list
                break; // item is found, exit for loop
            }

        itemToUnequip
            // .RemoveModifiers(playerStats); // reset player properties to the state before adding item modifier 
            .RemoveModifiers(player.stats); // reset player properties to the state before adding item modifier 
        itemToUnequip.RemoveItemEffect(); // unsubscribe special effect item

        player.health.SetHealthToPercent(savedHealthPercent); // preserve health percent even if item reduce max health
        AddItem(itemToUnequip); // add back to item list
    }
}