using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class UI_CraftPreview : MonoBehaviour
{
    private Inventory_Item itemToCraft;
    private Inventory_Storage storage;
    private UI_CraftPreviewSlot[] craftPreviwSlots;

    [Header("Item Previw Setup")] [SerializeField]
    private Image itemIcon;

    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemInfo;
    [SerializeField] private TextMeshProUGUI buttonText;


    public void SetupCraftPreviw(Inventory_Storage storage)
    {
        this.storage = storage;

        craftPreviwSlots =
            GetComponentsInChildren<UI_CraftPreviewSlot>(true); // collect all recipe in list for populating data later
        Debug.Log(craftPreviwSlots.Length);
        // turn off place-holder recipe ui
        foreach (var slot in craftPreviwSlots)
            slot.gameObject.SetActive(false);
    }

    // called by craft ui button to update craft preview ui and player's inventory 
    public void ConfirmCraft()
    {
        if (itemToCraft == null)
        {
            buttonText.text = "Pick an item.";
            return;
        }

        // update data stored in memory after craft
        if (storage.CanCraftItem(itemToCraft))
            storage.CraftItem(itemToCraft); // consume player inventory

        UpdateCraftPreviwSlots(); // update ui after craft
    }


    // populate data from selected craft slot
    // this method is called by ui button 
    public void UpdateCraftPreviw(Item_DataSO itemData)
    {
        itemToCraft = new Inventory_Item(itemData);

        itemIcon.sprite = itemData.itemIcon;
        itemName.text = itemData.itemName;
        itemInfo.text = itemToCraft.GetItemInfo();
        UpdateCraftPreviwSlots(); // update ui
    }

    // method to show recipe slot ui
    private void UpdateCraftPreviwSlots()
    {
        // turn off previous recipe preview slot ui
        foreach (var slot in craftPreviwSlots)
            slot.gameObject.SetActive(false);

        // update with new recipe data
        for (var i = 0; i < itemToCraft.itemData.craftRecipe.Length; i++)
        {
            var requiredItem = itemToCraft.itemData.craftRecipe[i]; // required recipe for crafting item
            var avaliableAmount = storage.GetAvailableAmountOf(requiredItem.itemData); // amount that player has
            var requiredAmount = requiredItem.stackSize; // amount needs

            craftPreviwSlots[i].gameObject.SetActive(true); // turn on recipe slot ui
            craftPreviwSlots[i].SetupPreviewSlot(requiredItem.itemData, avaliableAmount, requiredAmount);
        }
    }
}