using UnityEngine;

public class Object_ItemPickup : MonoBehaviour
{
    private SpriteRenderer sr;

    [SerializeField] private Item_DataSO itemData;

    private Inventory_Item itemToAdd; // class holding data for each inventory item
    private Inventory_Base inventory; // data structure to hold inventory items 

    private void Awake()
    {
        itemToAdd = new Inventory_Item(
            itemData); // store data in the class, later on can be passed to player when pick up
    }

    // OnValidate is an editor-time helper method that keeps the GameObject state in sync with Inspector values.
    // It runs whenever any Inspector value changes in Editor mode (before Play mode).
    // Editor mode and Play mode are two operational modes inside the same Unity process.
    // Editor mode runs continuously while Unity is open, whereas Play mode runs only when the game is playing.
    // Item_DataSO (ScriptableObject) acts as a centralized data manager for items.
    // When it is assigned to the itemData field in Unity, all relevant values of the GameObject
    // using this script are automatically updated by the Item_DataSO via OnValidate.           
    private void OnValidate()
    {
        if (itemData == null)
            return;

        sr = GetComponent<SpriteRenderer>();
        sr.sprite = itemData.itemIcon;
        gameObject.name = "Object_ItemPickup - " + itemData.itemName;
    }

    // what to do when player collide with this item
    // private void OnTriggerEnter2D(Collider2D collision)
    // {
    //     inventory = collision.GetComponent<Inventory_Base>(); // get the object of inventory item for pick-up
    //     if (inventory != null && inventory.CanAddItem())
    //     {
    //         inventory.AddItem(itemToAdd); // add inventory class with data to player's list
    //         Destroy(gameObject);
    //     }
    // }

    // method improve on the one above to stack objects 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Inventory_Player inventory = collision.GetComponent<Inventory_Player>(); // Inventory_Player inherit from Inventory_Base
        // but add functionality of creating list of material 
        // inventory = collision.GetComponent<Inventory_Base>(); // get the object of inventory item for pick-up

        if (inventory == null)
            return;

        Inventory_Item itemToAdd = new Inventory_Item(itemData);
        Inventory_Storage storage = inventory.storage; // store material to storage 
        

        if (itemData.itemType == ItemType.Material)
        {
            storage.AddMaterialToStash(itemToAdd);
            Destroy(gameObject);
            return;
        }
        
        // if space not reaching limit, or it can stack on same category 
        // var canAddItem = inventory.CanAddItem() || inventory.FindStackable(itemToAdd) != null;

        // if (inventory != null && inventory.CanAddItem())
        // if (canAddItem)
        if (inventory.CanAddItem(itemToAdd))
        {
            inventory.AddItem(itemToAdd); // add inventory class with data to player's list
            Destroy(gameObject);
        }
    }
}