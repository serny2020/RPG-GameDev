using System.Collections.Generic;
using UnityEngine;

public class Player_DropManager : Entity_DropManager
{
    [Header("PLAYER Drop Details")]
    [Range(0,100)]
    [SerializeField] private float chanceToLooseItem = 90f; // chance of loosing item
    private Inventory_Player inventory;

    private void Awake()
    {
        inventory = GetComponent<Inventory_Player>();
    }

    // chance of loosing item when player died 
    public override void DropItems()
    {
        // create new instance of list to avoid null pointer reference 
        List<Inventory_Item> inventoryCopy = new List<Inventory_Item>(inventory.itemList);
        List<Inventory_EquipmentSlot> eqiupCopy = new List<Inventory_EquipmentSlot>(inventory.equipList);

        // loop through the copy of player's inventory list
        // drop item from player's inventory list
        foreach (var item in inventoryCopy)
        {
            // chances of loosing item 
            if (Random.Range(0, 100) < chanceToLooseItem)
            {
                CreateItemDrop(item.itemData);
                inventory.RemoveFullStack(item); // remove item from player's actual inventory list
            }
        }

        // loose item from equipped list 
        foreach (var equip in eqiupCopy)
        {
            if (Random.Range(0, 100) < chanceToLooseItem && equip.HasItem())
            {
                var item = equip.GetEquipedItem();

                CreateItemDrop(item.itemData);
                inventory.UnequipItem(item); // remove item from player's actual equipped list
                inventory.RemoveFullStack(item); 
            }
        }
    }
}