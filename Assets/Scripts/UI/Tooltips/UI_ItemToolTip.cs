using System.Text;
using TMPro;
using UnityEngine;

public class UI_ItemToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemType;
    [SerializeField] private TextMeshProUGUI itemInfo;

    [SerializeField] private TextMeshProUGUI itemPrice; // tooltip of item prices
    [SerializeField] private Transform merchnatInfo;
    [SerializeField] private Transform inventoryInfo;

    // this used to show inventory tool tips when mouse hover icon
    // overloaded method from UI_ToolTip, like in UI_SkillToolTip used for skill tree
    // itemToShow passing data to item tool tips to show info
    // buyPrice to show price in merchant shop 
    public void ShowToolTip(bool show, RectTransform targetRect, Inventory_Item itemToShow,
        bool buyPrice = false, bool showMerchantInfo = false)
    {
        base.ShowToolTip(show, targetRect); // from UI_ToolTip for render location

        itemName.text = itemToShow.itemData.itemName;
        itemType.text = itemToShow.itemData.itemType.ToString();
        // itemInfo.text = GetItemInfo(itemToShow);
        itemInfo.text = itemToShow.GetItemInfo();

        merchnatInfo.gameObject.SetActive(showMerchantInfo); // show merchant info
        inventoryInfo.gameObject
            .SetActive(!showMerchantInfo); // show inventory info when ui character panel is open

        // show price
        var price = buyPrice ? itemToShow.buyPrice : Mathf.FloorToInt(itemToShow.sellPrice);
        var totalPrice = price * itemToShow.stackSize;
        var fullStackPrice = $"Price:{price}x{itemToShow.stackSize} - {totalPrice}g.";
        var singleStackPrice = $"Price:{price}g.";
        itemPrice.text = itemToShow.stackSize > 1 ? fullStackPrice : singleStackPrice;

        // set text color
        var color = GetColorByRarity(itemToShow.itemData.itemRarity);
        itemName.text = GetColoredText(color, itemToShow.itemData.itemName);
    }

    // method to show text color based on rarity 
    private string GetColorByRarity(int rarity)
    {
        if (rarity <= 100) return "white"; // Common
        if (rarity <= 300) return "green"; // Uncommon
        if (rarity <= 600) return "blue"; // Rare
        if (rarity <= 850) return "purple"; // Epic
        return "orange"; // Legendary
    }


    // public string GetItemInfo(Inventory_Item item)
    // {
    //     if (item.itemData.itemType == ItemType.Material)
    //         return "Used for crafting.";
    //
    //     // for showing consumable type item
    //     if (item.itemData.itemType == ItemType.Consumable)
    //         return item.itemData.itemEffect.effectDescription;
    //
    //
    //     var sb = new StringBuilder();
    //
    //     sb.AppendLine("");
    //
    //     foreach (var mod in item.modifiers)
    //     {
    //         // var modType = mod.statType.ToString();
    //         // var modValue = mod.value.ToString();
    //         var modType = GetStatNameByType(mod.statType); // stat name
    //         var modValue =
    //             IsPercentageStat(mod.statType) ? mod.value.ToString() + "%" : mod.value.ToString(); // stat value 
    //         sb.AppendLine("+ " + modValue + " " + modType);
    //     }
    //
    //     // show tooltip for unique buff item
    //     if (item.itemEffect != null)
    //     {
    //         sb.AppendLine("");
    //         sb.AppendLine("Unique effect:");
    //         sb.AppendLine(item.itemEffect.effectDescription);
    //     }
    //
    //     sb.AppendLine("");
    //     sb.AppendLine("");
    //
    //     return sb.ToString();
    // }
    //
    // // convert type to stat name for ui tool tip displaying  
    // private string GetStatNameByType(StatType type)
    // {
    //     switch (type)
    //     {
    //         case StatType.MaxHealth: return "Max Health";
    //         case StatType.HealthRegen: return "Health Regeneration";
    //         case StatType.Armor: return "Armor";
    //         case StatType.Evasion: return "Evasion";
    //
    //         case StatType.Strength: return "Strength";
    //         case StatType.Agility: return "Agility";
    //         case StatType.Intelligence: return "Intelligence";
    //         case StatType.Vitality: return "Vitality";
    //
    //         case StatType.AttackSpeed: return "Attack Speed";
    //         case StatType.Damage: return "Damage";
    //         case StatType.CritChance: return "Critical Chance";
    //         case StatType.CritPower: return "Critical Power";
    //         case StatType.ArmorReduction: return "Armor Reduction";
    //
    //         case StatType.FireDamage: return "Fire Damage";
    //         case StatType.IceDamage: return "Ice Damage";
    //         case StatType.LightningDamage: return "Lightning Damage";
    //
    //         case StatType.IceResistance: return "Ice Resistance";
    //         case StatType.FireResistance: return "Fire Resistance";
    //         case StatType.LightningResistance: return "Lightning Resistance";
    //         default: return "Unknown Stat";
    //     }
    // }
    //
    // // method used for showing percentage for particular type
    // private bool IsPercentageStat(StatType type)
    // {
    //     switch (type)
    //     {
    //         case StatType.CritChance:
    //         case StatType.CritPower:
    //         case StatType.ArmorReduction:
    //         case StatType.IceResistance:
    //         case StatType.FireResistance:
    //         case StatType.LightningResistance:
    //         case StatType.AttackSpeed:
    //         case StatType.Evasion:
    //             return true;
    //         default:
    //             return false;
    //     }
    // }
}