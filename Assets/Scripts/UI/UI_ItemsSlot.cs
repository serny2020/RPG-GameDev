using TMPro;
using UnityEngine;
using UnityEngine.UI;

// place holder class inside ui inventory list 
// logic of different rendering depending on the item picked up 
public class UI_ItemsSlot : MonoBehaviour
{
    public Inventory_Item itemInSlot { get; private set; }

    [Header("UI Slot Setup")] [SerializeField]
    private Image itemIcon;

    [SerializeField] private TextMeshProUGUI itemStackSize;

    public void UpdateSlot(Inventory_Item item)
    {
        itemInSlot = item;

        // when noting is picked up
        // set place holder transparent
        if (itemInSlot == null)
        {
            itemStackSize.text = ""; // number count is 0
            itemIcon.color = Color.clear; // transparent color
            return; // when ui inventory is full, nothing should be add for rendering
        }

        // rendering item when added to ui inventory list (picked up)
        var color = Color.white;
        color.a = .9f;
        itemIcon.color = color;
        itemIcon.sprite = itemInSlot.itemData.itemIcon; // rendering picked up item icon 

        itemStackSize.text = item.stackSize > 1 ? item.stackSize.ToString(): ""; // indicate number of same items in this slot
    }
}