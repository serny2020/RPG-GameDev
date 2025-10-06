using System.Collections.Generic;
using UnityEngine;

public class Inventory_Merchant : Inventory_Base
{
    private Inventory_Player inventory;

    [SerializeField] private ItemList_DataSO shopData; // list SO holding merchant's item data SO
    [SerializeField] private int minItemsAmount = 4;

    protected override void Awake()
    {
        base.Awake();
        FillShopList();
    }

    // try to buy item, buyFullStack indicating if item tried to buy is fullstack 
    public void TryBuyItem(Inventory_Item itemToBuy, bool buyFullStack)
    {
        // decide if buying full stack
        var amountToBuy = buyFullStack ? itemToBuy.stackSize : 1;

        // need to check individual item of current stash
        for (var i = 0; i < amountToBuy; i++)
        {
            if (inventory.gold < itemToBuy.buyPrice)
            {
                // if gold is not enough
                Debug.Log("Not enough money!");
                return;
            }

            if (itemToBuy.itemData.itemType == ItemType.Material)
            {
                // if item tried to buy is material, add to player's material stash
                inventory.storage.AddMaterialToStash(itemToBuy);
            }
            else
            {
                if (inventory.CanAddItem(itemToBuy))
                {
                    // if is inventory, add to player's inventory 
                    var itemToAdd = new Inventory_Item(itemToBuy.itemData); // need new instance same as
                    // inventory_storage:FromStorageToPlayer
                    // since stack size is attached to same reference 
                    // we need new instance to separate 

                    inventory.AddItem(itemToAdd); // add to player's inventory 
                }
            }

            inventory.gold = inventory.gold - itemToBuy.buyPrice; // consume money
            RemoveOneItem(itemToBuy); // remove from merchant 
        }

        TriggerUpdateUI(); // update ui
    }

    // method sell item from player's inventory, optional sell whole stack
    // current implementation remove item from player's inventory and reduce player's gold, not add back to merchant 
    public void TrySellItem(Inventory_Item itemToSell, bool sellFullStack)
    {
        var amountToSell = sellFullStack ? itemToSell.stackSize : 1;

        for (var i = 0; i < amountToSell; i++)
        {
            var sellPrice = Mathf.FloorToInt(itemToSell.sellPrice);

            inventory.gold = inventory.gold + sellPrice;
            inventory.RemoveOneItem(itemToSell); // remove from player's inventory 
        }

        TriggerUpdateUI(); // update ui
    }

    // fill up merchant list with some probabilities
    public void FillShopList()
    {
        itemList.Clear(); // refresh merchant current inventory list
        var possibleItems = new List<Inventory_Item>(); // list of inventory items in memory 
        // notice that this is not the items rendered in ui, it just converts ItemList_DataSO to list of Inventory_Item

        // pick random item from ItemList_DataSO and add to merchant list in memory
        foreach (var itemData in shopData.itemList)
        {
            // range is exclusive at end, so adding 1
            // pick stack sice randomly 
            var randmoziedStack = Random.Range(itemData.minStackSizeAtShop, itemData.maxStackSizeAtShop + 1);
            var finalStack =
                Mathf.Clamp(randmoziedStack, 1,
                    itemData.maxStackSize); // ensure random value is within allow max stack size

            var itemToAdd = new Inventory_Item(itemData); // separate new instance of item
            itemToAdd.stackSize = finalStack; // set stack number of that stash 

            possibleItems.Add(itemToAdd); // add to merchant's list in memory
        }

        // pick item from merchant's memory list to ui and save it to List<Inventory_Item> in memory for actual trading 
        var randomItemAmount = Random.Range(minItemsAmount, maxInventorySize + 1); // random pick one from the possibleItem list
        // clap with to be less than actual items in possibleItem list
        var finalAmount = Mathf.Clamp(randomItemAmount, 1, possibleItems.Count);

        // fill up the merchant's list
        for (var i = 0; i < finalAmount; i++)
        {
            var randomIndex = Random.Range(0, possibleItems.Count);
            var item = possibleItems[randomIndex]; // index to pick, notice this item comes with stack number, so stack number is not random
            // stack is randomly picked when creating possibleItems 

            if (CanAddItem(item))
            {
                possibleItems.Remove(item); // remove from previous random generated possibleItem list
                AddItem(item); // add to merchant's actual list
            }
        }

        TriggerUpdateUI(); // notify ui of changes 
    }


    // initializer to access player's inventory 
    public void SetInventory(Inventory_Player inventory)
    {
        this.inventory = inventory;
    }
}