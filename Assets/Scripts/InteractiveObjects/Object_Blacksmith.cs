using UnityEngine;

public class Object_Blacksmith : Object_NPC, IInteractable
{
    private Animator anim;
    private Inventory_Storage storage; // get the storage ui
    private Inventory_Player inventory; // get the player inventory ui used in inventory_storage class

    protected override void Awake()
    {
        base.Awake();
        anim = GetComponentInChildren<Animator>();
        anim.SetBool("isBlacksmith",
            true); // blacksmith share animator controller with merchant, play its own animation
        storage = GetComponent<Inventory_Storage>();
    }

    public void Interact()
    {
        // update storage ui and its data in memory
        ui.storageUI.SetupStorageUI(storage);
        ui.storageUI.gameObject.SetActive(true); // turn on and display the storage ui
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        inventory = player.GetComponent<Inventory_Player>(); // player is object of collision 
        storage.SetInventory(inventory); // passing player's inventory data via class to inventory_storage class 
        // this is for manipulating the item data between storage and player 
    }

    // turn off tooltips when player exit collider
    protected override void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);
        ui.SwitchOffAllTooltips(); // turn off tooltips
        ui.storageUI.gameObject.SetActive(false); // turn off and hide the storage inventory object
        // ui.craftUI.gameObject.SetActive(false);
    }
}