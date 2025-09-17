using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// place holder class inside ui inventory list 
// logic of different rendering depending on the item picked up 
public class UI_ItemSlot : MonoBehaviour, IPointerDownHandler
{
    public Inventory_Item itemInSlot { get; private set; }
    protected Inventory_Player inventory;

    [Header("UI Slot Setup")] [SerializeField]
    private Image itemIcon;

    [SerializeField] private TextMeshProUGUI itemStackSize;

    protected virtual void Awake()
    {
        // find any object by type is a costly operator by searching the entire scene 
        inventory = FindAnyObjectByType<Inventory_Player>(); // get player inventory used to apply modifier
    }

    // when icon is trigger by mouse from inventory ui
    // transfer item from player list to equip list and
    // application modification to player, remove it from inventory ui
    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (itemInSlot == null)
            return;

        inventory.TryEquipItem(itemInSlot); // find matching type in equip list and move from inventory list 
    }

    public void UpdateSlot(Inventory_Item item)
    {
        itemInSlot = item;

        // when noting is picked up
        // set place-holder transparent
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

        itemStackSize.text =
            item.stackSize > 1 ? item.stackSize.ToString() : ""; // indicate number of same items in this slot
    }
}