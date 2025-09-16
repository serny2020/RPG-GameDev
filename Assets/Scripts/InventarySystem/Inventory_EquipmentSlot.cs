using System;
using UnityEngine;

[Serializable]
public class Inventory_EquipmentSlot
{
    public ItemType slotType;
    public Inventory_Item equipedItem;

    public Inventory_Item GetEquipedItem()
    {
        return equipedItem;
    }

    // check if there is slot in the list with null item to avoid null pointer reference 
    public bool HasItem()
    {
        return equipedItem != null && equipedItem.itemData != null;
    }
}