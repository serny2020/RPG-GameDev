using System.Collections.Generic;
using UnityEngine;

// class with logic of rendering ui inventory list
public class UI_Inventory : MonoBehaviour
{
    private UI_ItemsSlot[] uiItemsSlots;
    private Inventory_Base inventory;

    private void Awake()
    {
        uiItemsSlots = GetComponentsInChildren<UI_ItemsSlot>();
        inventory = FindFirstObjectByType<Inventory_Base>();
        inventory.OnInventoryChanged += UpdateInventorySlots; // resigter evnets on listener 

        UpdateInventorySlots(); // initial inventory list, all place holder image icons are set to transparent  
    }

    // method with logic of rendering when player pick up something 
    private void UpdateInventorySlots()
    {
        var itemList = inventory.itemList; // get player inventory list

        // render items from player list to ui inventory list 
        for (var i = 0; i < uiItemsSlots.Length; i++)
            if (i < itemList.Count)
                // new thing picked up, rendering data from player inventory to ui inventory list
                uiItemsSlots[i].UpdateSlot(itemList[i]);
            else
                // inventory list reaches its capacity
                // nothing is added 
                uiItemsSlots[i].UpdateSlot(null);
    }
}