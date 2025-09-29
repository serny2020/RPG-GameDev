using UnityEngine;

// root class of storage ui
// responsible for passing data to all ui slots 
public class UI_Storage : MonoBehaviour
{
    private Inventory_Player inventory; // reference to player inventory for updating ui item slot
    private Inventory_Storage storage; // reference to storage 

    [SerializeField] private UI_ItemSlotParent inventoryParent;
    [SerializeField] private UI_ItemSlotParent storageParent; // stashable storage ui
    [SerializeField] private UI_ItemSlotParent materialStashParent; // stashable material ui

    // method to set up the storage data for each storage slot ui
    // and update the slot ui
    public void SetupStorageUI(Inventory_Storage storage)
    {
        this.storage = storage;
        inventory = storage.playerInventory;

        // (1) update storage slot ui
        storage.OnInventoryChange += UpdateUI;
        UpdateUI();

        // (2) update data 
        // get all storage slots from children
        UI_StorageSlot[] storageSlots = GetComponentsInChildren<UI_StorageSlot>();
        
        // set up all slot data
        foreach (var slot in storageSlots)
            slot.SetStorage(storage);
    }

    // private void OnEnable()
    // {
    //     UpdateUI();
    // }
    
    // method to update both player inventory and storage slots ui based on data 
    private void UpdateUI()
    {
        if (storage == null)
            return;

        inventoryParent.UpdateSlots(inventory.itemList);
        storageParent.UpdateSlots(storage.itemList);
        materialStashParent.UpdateSlots(storage.materialStash); // update material stashable ui based on data in memory
    }

}
