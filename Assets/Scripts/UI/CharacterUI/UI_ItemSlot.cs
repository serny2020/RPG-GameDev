using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// place holder class inside ui inventory list 
// logic of different rendering depending on the item picked up 
public class UI_ItemSlot : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Inventory_Item itemInSlot { get; private set; }
    protected Inventory_Player inventory;
    protected UI ui; // for calling show item tool tip method
    protected RectTransform rect; // get the relative position of icon in inventory ui to show tool tip

    [Header("UI Slot Setup")] [SerializeField]
    protected Image itemIcon;

    [SerializeField] protected TextMeshProUGUI itemStackSize; // subscript shows number of items in the same slot
    
    [SerializeField] protected GameObject defaultIcon; // icon placeholder

    protected virtual void Awake()
    {
        ui = GetComponentInParent<UI>(); // used to call method to show item tooltip 
        rect = GetComponent<RectTransform>(); // rendering item tool tips beside icon
        // find any object by type is a costly operator by searching the entire scene 
        inventory = FindAnyObjectByType<Inventory_Player>(); // get player inventory used to apply modifier
    }

    // when icon is trigger by mouse from inventory ui
    // transfer item from player list to equip list and
    // application modification to player, remove it from inventory ui
    public virtual void OnPointerDown(PointerEventData eventData)
    {
        // return if current slot is empty or is of type material 
        if (itemInSlot == null || itemInSlot.itemData.itemType == ItemType.Material)
            return;

        var alternativeInput = Input.GetKey(KeyCode.LeftControl); // to drop items 

        if (alternativeInput)
        {
            // if left control is pressed and mouse click, remove item from player inventory (either right click or left click)
            inventory.RemoveOneItem(itemInSlot); // drop item if left control is pressed 
        }
        else
        {
            // apply changes based of item type
            if (itemInSlot.itemData.itemType == ItemType.Consumable)
            {
                // moved to inventory_base
                // if (itemInSlot.itemEffect.CanBeUsed() == false)
                //     // for buff to avoid use more than once in a row
                //     // other consumable items' CanBeUsed default to be true
                //     return;

                inventory.TryUseItem(itemInSlot); // apply changes to player if is consumable item
            }
            else
            {
                inventory.TryEquipItem(itemInSlot); // find matching type in equip list and move from inventory list 
            }

            // disable displaying item tool tip when item added to equip list (mouse click)
            if (itemInSlot == null)
                ui.itemToolTip.ShowToolTip(false, null);
        }
    }

    // method to update the slot ui
    public void UpdateSlot(Inventory_Item item)
    {
        itemInSlot = item;
        
        // ui default icon placeholder
        if(defaultIcon != null)
            defaultIcon.gameObject.SetActive(itemInSlot == null);
        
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

    // show tool tips when hover over item in inventory 
    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        // if nothing in inventory list, return 
        if (itemInSlot == null)
            return;
        ui.itemToolTip.ShowToolTip(true, rect, itemInSlot);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // move tool tips away when mouse exit border of icon
        ui.itemToolTip.ShowToolTip(false, null);
    }
}