using UnityEngine;
using UnityEngine.EventSystems;

// class that is responsible for modifying actual data of storage in memory
public class UI_StorageSlot : UI_ItemSlot
{
    private Inventory_Storage storage;

    // enum used to check whether it is a slot from player or storage
    public enum StoragesSlotType
    {
        StorageSlot,
        PlayerInventorySlot
    }

    public StoragesSlotType slotType;

    // get data for each storage slot
    public void SetStorage(Inventory_Storage storage)
    {
        this.storage = storage;
    }


    // update actual inventory list in memory by moving items from one storage to the other storage 
    public override void OnPointerDown(PointerEventData eventData)
    {
        if (itemInSlot == null)
            return;

        var transferFullStack =
            Input.GetKey(KeyCode.LeftControl); // old input system for moving full stack while holding control

        // current clicked item is from storage
        // move it to player inventory
        if (slotType == StoragesSlotType.StorageSlot)
            storage.FromStorageToPlayer(itemInSlot, transferFullStack);

        // current clicked item is from player inventory, move to storage
        if (slotType == StoragesSlotType.PlayerInventorySlot)
            storage.FromPlayerToStorage(itemInSlot, transferFullStack);

        // close tooltip 
        ui.itemToolTip.ShowToolTip(false, null);
    }
}