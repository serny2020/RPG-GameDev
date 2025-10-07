using UnityEngine;

public class Object_ItemPickup : MonoBehaviour
{
    private Inventory_Item itemToAdd; // class holding data for each inventory item
    private Inventory_Base inventory; // data structure to hold inventory items 

    // item drop and burst outward effect 
    [SerializeField] private Vector2 dropForce = new(3, 10);
    [SerializeField] private Item_DataSO itemData;
    [Space] [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Collider2D col;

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
        SetupVisuals();
    }

    // create item when enemy was killed
    public void SetupItem(Item_DataSO itemData)
    {
        this.itemData = itemData;
        SetupVisuals(); // generate item 

        // item burst out
        var xDropForce = Random.Range(-dropForce.x, dropForce.x);
        rb.linearVelocity = new Vector2(xDropForce, dropForce.y);
        col.isTrigger = false; // player can't pick up when item is flying
    }

    private void SetupVisuals()
    {
        sr.sprite = itemData.itemIcon;
        gameObject.name = "Object_ItemPickup - " + itemData.itemName;
    }

    // Unity function to stop item flying when collide on ground is detected 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground") && col.isTrigger == false)
        {
            col.isTrigger = true; // collision called only once when hit on ground
            rb.constraints = RigidbodyConstraints2D.FreezeAll; // set up rigid body constraint on all directions 
        }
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
        var inventory = collision.GetComponent<Inventory_Player>(); // Inventory_Player inherit from Inventory_Base
        // but add functionality of creating list of material 
        // inventory = collision.GetComponent<Inventory_Base>(); // get the object of inventory item for pick-up

        // if item_pickup is not collide with player(ground), return 
        if (inventory == null)
            return;

        var itemToAdd = new Inventory_Item(itemData);
        var storage = inventory.storage; // store material to storage 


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