using UnityEngine;

// class acts like a container for all the data 
// centralized item data manager from ScriptableObject data container
// ScriptableObject is asset file that holds data 
// when working with OnValidate, it can help manage data in unity inspector 
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Material item", fileName = "Material data - ")]
public class Item_DataSO : ScriptableObject
{
    [Header("Merchant details")] [Range(0, 10000)]
    public int itemPrice = 100;

    public int minStackSizeAtShop = 1;

    public int maxStackSizeAtShop = 1; // max stack size in merchant's list


    [Header("Drop Details")] [Range(0, 1000)]
    public int itemRarity = 100;

    [Range(0, 100)] public float dropChance;
    [Range(0, 100)] public float maxDropChance = 65f; // item drop chance by default is not 100%


    [Header("Craft details")] public Inventory_Item[] craftRecipe; // craft item recipe details


    [Header("Item details")] public string itemName;
    public Sprite itemIcon;
    public ItemType itemType;
    public int maxStackSize = 1; // stack similar items (stack size in player's inventory)


    [Header("Item effect")] public ItemEffect_DataSO itemEffect; // object defining item behavior

    // update drop chance of item in inspector
    private void OnValidate()
    {
        dropChance = GetDropChance(); // kind of callback function to update values in inspector 
    }

    // calculate the drop change on item
    public float GetDropChance()
    {
        float maxRarity = 1000; // rare item have higher score and lower chance to drop out 
        var chance =
            (maxRarity - itemRarity + 1) / maxRarity *
            100; //+1 in numerator means every item have at least 0.01 percent to drop

        return Mathf.Min(chance, maxDropChance); // drop chance is min of rarity and max chance to drop 
    }
}