using UnityEngine;
using UnityEngine.EventSystems;

public class UI_MerchantSlot : UI_ItemSlot
{
    private Inventory_Merchant merchant; // get merchant data from memory (c# class)

    // merchant slot and player slot displayed at same panel 
    public enum MerchantSlotType
    {
        MerchantSlot,
        PlayerSlot
    }

    public MerchantSlotType slotType;

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (itemInSlot == null)
            return;

        var rightButton = eventData.button == PointerEventData.InputButton.Right; // trading item
        var leftButton = eventData.button == PointerEventData.InputButton.Left; // equip item

        if (slotType == MerchantSlotType.PlayerSlot)
        {
            if (rightButton)
            {
                // sell item
                var sellFullStack = Input.GetKey(KeyCode.LeftControl); // if right click with control, sell entire items
                merchant.TrySellItem(itemInSlot, sellFullStack);
            }
            else if (leftButton)
            {
                // equip item
                base.OnPointerDown(eventData);
            }
        }
        else if (slotType == MerchantSlotType.MerchantSlot)
        {
            if (leftButton)
                return; // Left click does nothing

            // buy item on merchant class
            var buyFullStack = Input.GetKey(KeyCode.LeftControl); // if right click with control, buy entire items
            merchant.TryBuyItem(itemInSlot, buyFullStack);
        }

        ui.itemToolTip.ShowToolTip(false, null); // disable tool tips 
    }

    // show tooltip with item price
    public override void OnPointerEnter(PointerEventData eventData)
    {
        if(itemInSlot == null) return;
    
        if (slotType == MerchantSlotType.MerchantSlot)
            // show price if in merchant slot
            ui.itemToolTip.ShowToolTip(true, rect, itemInSlot, true, true);
        else
            // show merchant info if in player's inventory slot
            ui.itemToolTip.ShowToolTip(true,rect, itemInSlot, false, true);
    }

    // init with merchant data
    public void SetupMerchantUI(Inventory_Merchant merchant)
    {
        this.merchant = merchant;
    }
}