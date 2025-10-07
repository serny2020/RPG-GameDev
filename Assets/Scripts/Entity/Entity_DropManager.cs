using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Entity_DropManager : MonoBehaviour
{
    [SerializeField] private GameObject itemDropPrefab;
    [SerializeField] private ItemList_DataSO dropData;

    [Header("Drop restrctions")] [SerializeField]
    private int maxRarityAmount = 1200;

    [SerializeField] private int maxItemsToDrop = 3;

    private void Update()
    {
        // old input system for testing
        // drop item when x is pressed
        if (Input.GetKeyDown(KeyCode.X))
            DropItems();
    }

    // function to drop items 
    public virtual void DropItems()
    {
        if (dropData == null)
        {
            Debug.Log("You need to assign drop data on entity" + gameObject.name);
            return;
        }

        var itemsToDrop = RollDrops(); // get list of final drop items 
        var amountToDrop = Mathf.Min(itemsToDrop.Count, maxItemsToDrop); // number of item to drop

        for (var i = 0; i < amountToDrop; i++) CreateItemDrop(itemsToDrop[i]); // drop item
    }

    // create instance of item and set up data
    protected void CreateItemDrop(Item_DataSO itemToDrop)
    {
        var newItem =
            Instantiate(itemDropPrefab, transform.position, Quaternion.identity); // create instance of item to drop
        newItem.GetComponent<Object_ItemPickup>().SetupItem(itemToDrop); // set up item 
    }


    // calculate item that should drop based on probabilities of all items in the list and their rarity
    public List<Item_DataSO> RollDrops()
    {
        var possibleDrops = new List<Item_DataSO>();
        var finalDrops = new List<Item_DataSO>();
        float maxRarityAmount = this.maxRarityAmount; // fix amount of rarity, local changes won't affect the global one

        // Step 1: Roll each item based on rarity and max drop chance
        // loop all items in the list and via random pick to check the chance of getting it 
        foreach (var item in dropData.itemList)
        {
            var dropChance = item.GetDropChance();

            // pick item if the rolling chance is slower than threshold
            if (Random.Range(0, 100) <= dropChance)
                possibleDrops.Add(item);
        }

        // Step 2: Sort by rarity (highest to lowest)
        // higher rarity in the possible pool should have higher priority to get drop out in final list
        possibleDrops = possibleDrops.OrderByDescending(item => item.itemRarity).ToList();

        // Step 3: Add items to final drop list until rarity limit on entity is reached
        // limit on the number of items to drop based on constraints of total rarity
        foreach (var item in possibleDrops)
            if (maxRarityAmount > item.itemRarity)
            {
                finalDrops.Add(item); // add item to final drop list 
                maxRarityAmount = maxRarityAmount - item.itemRarity; // reduce it corresponding rarity when item drops
            }

        return finalDrops;
    }
}