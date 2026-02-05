using UnityEngine;

public class Object_Merchant : Object_NPC, IInteractable
{
    private Inventory_Player inventory;
    private Inventory_Merchant merchant;

    protected override void Awake()
    {
        base.Awake();
        merchant = GetComponent<Inventory_Merchant>(); // used for calculating actual items in memory
    }

    protected override void Update()
    {
        base.Update();

        // old input system
        // refresh merchant's list (generate new random items) 
        if (Input.GetKeyDown(KeyCode.Z))
            merchant.FillShopList();
    }

    public void Interact()
    {
        ui.merchantUI.SetupMerchantUI(merchant, inventory); // set up merchant ui
        // ui.merchantUI.gameObject.SetActive(true); // display merchant list ui
        ui.OpenMerchantUI(true); // display merchant list ui
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        inventory = player.GetComponent<Inventory_Player>(); // init with player's inventory 
        merchant.SetInventory(inventory); // pass player's inventory 
    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);
        ui.HideAllTooltips(); // turn off tool tips
        // ui.merchantUI.gameObject.SetActive(false); // turn off merchant list ui
        ui.OpenMerchantUI(false); // turn off merchant list ui
    }
    // public void Interact()
    // {
    //     Debug.Log("Open merchant's shop");
    // }
}