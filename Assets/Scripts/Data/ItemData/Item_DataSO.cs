using UnityEngine;

// class acts like a container for all the data 
// centralized item data manager from ScriptableObject data container
// ScriptableObject is asset file that holds data 
// when working with OnValidate, it can help manage data in unity inspector 
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Material item", fileName = "Material data - ")]
public class Item_DataSO : ScriptableObject
{
    public string itemName;
    public Sprite itemIcon;
    public ItemType itemType;
    public int maxStackSize = 1; // stack similar items 
    [Header("Item effect")] public ItemEffect_DataSO itemEffect; // object defining item behavior
    [Header("Craft details")] public Inventory_Item[] craftRecipe; // craft item recipe details
}