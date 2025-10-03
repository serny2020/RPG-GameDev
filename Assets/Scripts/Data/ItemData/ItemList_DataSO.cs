using UnityEngine;

// represent list of items used to craft item
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item list", fileName = "List of items - ")]
public class ItemList_DataSO : ScriptableObject
{
    public Item_DataSO[] itemList;
}