using UnityEngine.UI;
using TMPro;
using UnityEngine;

// class used by craftslot ui button to set up data
public class UI_CraftSlot : MonoBehaviour
{
    private Item_DataSO itemToCraft;
    [SerializeField] private UI_CraftPreview craftPreviw; // get preview class from inspector reference


    [SerializeField] private Image craftItemIcon; // preset icon image
    [SerializeField] private TextMeshProUGUI craftItemName;


    // populate data for craft slot
    public void SetupButton(Item_DataSO craftData)
    {
        itemToCraft = craftData;
        craftItemIcon.sprite = craftData.itemIcon;
        craftItemName.text = craftData.itemName;
    }

    public void UpdateCraftPreviw()
    {
        craftPreviw.UpdateCraftPreviw(itemToCraft);
    }
}