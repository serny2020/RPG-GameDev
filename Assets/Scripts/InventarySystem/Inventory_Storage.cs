using UnityEngine;

// class holding the actual objects of each item for storage in memory 
// responsible for moving item between player's inventory and storage 
public class Inventory_Storage : Inventory_Base
{
    public Inventory_Player playerInventory { get; private set; }
    
    // method to get the reference to player inventory 
    public void SetInventory(Inventory_Player inventory) => this.playerInventory = inventory;

    // method move item from player to storage
    public void FromPlayerToStorage(Inventory_Item item)
    {
        // int transferAmount = transferFullStack ? item.stackSize : 1;

        // for (int i = 0; i < transferAmount; i++)
        // {
            if (CanAddItem(item))
            {
                // here create new instance of object item from scriptable data passed in
                var itemToAdd = new Inventory_Item(item.itemData);
                
                // move items from player to storage
                playerInventory.RemoveItem(item);
                AddItem(itemToAdd);
            }
        // }

        TriggerUpdateUI();
    }

    public void FromStorageToPlayer(Inventory_Item item)
    {
        // int transferAmount = transferFullStack ? item.stackSize : 1;

        // for (int i = 0; i < transferAmount; i++)
        // {
            if (playerInventory.CanAddItem(item))
            {
                var itemToAdd = new Inventory_Item(item.itemData);

                RemoveItem(item);
                playerInventory.AddItem(itemToAdd);
            }
        // }


        TriggerUpdateUI();
    }
}
