using System.Collections.Generic;
using TMPro;
using UnityEngine;

// class with logic of rendering ui inventory list
// this is the root class of ui inventory slot and ui equipment slot
public class UI_Inventory : MonoBehaviour
{
    private Inventory_Player inventory; // used for equip list 

    // set reference to inventory list and equipment list from children component
    // [SerializeField] private Transform uiItemSlotParent;
    // private UI_ItemSlot[] uiItemSlots;
    [SerializeField] private UI_ItemSlotParent inventorySlotsParent;// attach reference from to parent script
    [SerializeField] private UI_EquipSlotParent uiEquipSlotParent; // refactor out the UpdateEquipmentSlots() to UI_EquipSlotParent
    // private UI_EquipSlot[] uiEquipSlots;
    // [SerializeField] private Transform uiEquipSlotParent;
    [SerializeField] private TextMeshProUGUI goldText; // display gold amount in ui

    private void Awake()
    {
        // uiItemSlots = uiItemSlotParent.GetComponentsInChildren<UI_ItemSlot>();
        // uiEquipSlots = uiEquipSlotParent.GetComponentsInChildren<UI_EquipSlot>(); // refactored to UI_EquipSlotParent

        // uiItemSlots = GetComponentsInChildren<UI_ItemSlot>();
        inventory =
            FindFirstObjectByType<Inventory_Player>(); // used to get cached list from player, to keep it consistent
                                                       // used FindFirstObjectByType instead of FindAnyObjectByType to
                                                       // ensure unity returns the same one on current run
        // inventory.OnInventoryChange += UpdateInventorySlots; // register events on listener 
        // UpdateInventorySlots(); // initial inventory list, all place-holder image icons are set to transparent  
        inventory.OnInventoryChange += UpdateUI; // update both inventory and equipment ui
        UpdateUI();
    }

    // display data load from save system
    private void OnEnable()
    {
        if (inventory == null)
            return;

        UpdateUI();
    }
    
    // method to update inventory and equip ui
    private void UpdateUI()
    {
        // UpdateInventorySlots();
        inventorySlotsParent.UpdateSlots(inventory.itemList); // refactored out method to inventory slots parent, 
        // since updateSlots will be used in storage (need to update both storage and player inventory component)
        // refactor to a paren class allowed for resued the code
        // UpdateEquipmentSlots(); // refactor this method to UI_EquipSlotParent called below
        uiEquipSlotParent.UpdateEquipmentSlots(inventory.equipList);
        goldText.text = inventory.gold.ToString("N0") + "g."; // format gold amount text in ui
    }

    // method with render inventory ui from itemList in memory
    // private void UpdateInventorySlots()
    // {
    //     var itemList = inventory.itemList; // get player inventory list (from inventory base class)
    //
    //     // render items from player list to ui inventory list 
    //     for (var i = 0; i < uiItemSlots.Length; i++)
    //         if (i < itemList.Count)
    //             // new thing picked up, rendering data from player inventory to ui inventory list
    //             uiItemSlots[i].UpdateSlot(itemList[i]);
    //         else
    //             // inventory list reaches its capacity
    //             // nothing is added 
    //             uiItemSlots[i].UpdateSlot(null);
    // }

    // method to render equipment ui from equipList in memory
    // private void UpdateEquipmentSlots()
    // {
    //     var playerEquipList = inventory.equipList; // get equip list (from inventory player derived from inventory base)
    //
    //     for (var i = 0; i < uiEquipSlots.Length; i++)
    //     {
    //         var playerEquipSlot = playerEquipList[i];
    //
    //         // check if there is a spot 
    //         if (playerEquipSlot.HasItem() == false)
    //             uiEquipSlots[i].UpdateSlot(null);
    //         else
    //             uiEquipSlots[i].UpdateSlot(playerEquipSlot.equippedItem);
    //     }
    // }
}