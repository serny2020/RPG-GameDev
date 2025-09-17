using System;
using UnityEngine;

// class to represent as place-holder of type (category) for player to equip 
[Serializable]
public class Inventory_EquipmentSlot
{
    public ItemType slotType;
    public Inventory_Item equippedItem;

    public Inventory_Item GetEquipedItem()
    {
        return equippedItem;
    }

    // check if there is slot in the list with null item to avoid null pointer reference 
    public bool HasItem()
    {
        return equippedItem != null && equippedItem.itemData != null;
    }
}