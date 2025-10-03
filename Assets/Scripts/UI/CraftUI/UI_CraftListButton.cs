using UnityEngine;

// class represent the item that need to be crafted 
public class UI_CraftListButton : MonoBehaviour
{
    [SerializeField] private ItemList_DataSO craftData; // list of craft items

    private UI_CraftSlot[]
        craftSlots; // list of ui craft slot from parent (ui_craft), used to set up data of each craft slot

    // get the reference from craft slot, store in current class to populate data
    public void SetCraftSlots(UI_CraftSlot[] craftSlots)
    {
        this.craftSlots = craftSlots;
    }

    // this method is called by ui button component 
    // populate data in ui
    public void UpdateCraftSlots()
    {
        if (craftData == null)
        {
            Debug.Log("You need to assign craft list data!");
            return;
        }

        // turn off previous item's craft slot
        foreach (var slot in craftSlots) slot.gameObject.SetActive(false);

        // populate new data for craft book for each item listed in itemlist_dataSO 
        for (var i = 0; i < craftData.itemList.Length; i++)
        {
            var itemData = craftData.itemList[i]; // get item data

            craftSlots[i].gameObject.SetActive(true); // activate craft slot ui
            craftSlots[i].SetupButton(itemData); // populate data for craft slot
        }
    }
}