using System.Collections.Generic;
using UnityEngine;

// class responsible for updating slots ui based on the data in memory
// storage inventory, player inventory and inventory component are all attach this same script 
// thus, all data are set as global shared among those classes
public class UI_ItemSlotParent : MonoBehaviour
{
    private UI_ItemSlot[] slots;

    
    // method to update ui of all storage child slots
    // since ui_storageSlot inherit ui_itemSlot, this method updates both inventory ui
    public void UpdateSlots(List<Inventory_Item> itemList)
    {
        if(slots == null)
            slots = GetComponentsInChildren<UI_ItemSlot>();

        for (int i = 0; i < slots.Length; i++)
        {
            if (i < itemList.Count)
            {
                slots[i].UpdateSlot(itemList[i]); // update the slot ui
            }
            else
            {
                slots[i].UpdateSlot(null);
            }
        }
    }
}
