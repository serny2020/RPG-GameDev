using System;
using UnityEngine;

// equipment data used to add onto player
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Equipment item", fileName = "Equipment data - ")]
public class Equipment_DataSO : Item_DataSO
{
    [Header("Item modifiers")] public ItemModifier[] modifiers;
}

// properties add onto player if equipped with this object
[Serializable]
public class ItemModifier
{
    public StatType statType; // add-on type
    public float value; // add-on value
}