using UnityEngine;

// parent class of all craft slot ui,
// use getComponentInChildren to collect all slot ui and data 
public class UI_Craft : MonoBehaviour
{
    [SerializeField] private UI_ItemSlotParent inventoryParent;
    private Inventory_Player inventory;

    private UI_CraftPreview craftPreviewUI;
    private UI_CraftSlot[] craftSlots; // all craft slot ui
    private UI_CraftListButton[] craftListButtons; // all item need to be crafted

    // private void Awake()
    // {
    //     SetupCraftListButtons();
    // }

    // init craft list preview slot ui
    public void SetupCraftUI(Inventory_Storage storage)
    {
        // update the player's inventory ui
        inventory = storage.playerInventory;
        inventory.OnInventoryChange += UpdateUI; // subscribe for updating changes in player's inventory for any changes
        UpdateUI(); // update player inventory ui in craft ui

        craftPreviewUI = GetComponentInChildren<UI_CraftPreview>(true); // collect all ui_craftPreview in predecessors
        craftPreviewUI.SetupCraftPreviw(storage); // init caftPreview slot with storage value
        SetupCraftListButtons();
    }

    // used to set up craft list (below the category section)
    private void SetupCraftListButtons()
    {
        craftSlots = GetComponentsInChildren<UI_CraftSlot>(true); // get all children's ui_craft slot to set up data
        // getComponentInChildren returns a list of components
        craftListButtons = GetComponentsInChildren<UI_CraftListButton>(true); // item need to be crafted 

        // turn off craft slot placeholder ui
        foreach (var slot in craftSlots)
            slot.gameObject.SetActive(false);

        // passing list of all craft slot and populate data for all craft slots 
        foreach (var button in craftListButtons)
            button.SetCraftSlots(craftSlots);
    }

    // used to update player's inventory ui
    private void UpdateUI()
    {
        inventoryParent.UpdateSlots(inventory.itemList);
    }
}