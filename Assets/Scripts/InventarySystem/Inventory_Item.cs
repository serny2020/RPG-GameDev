using System;
using System.Text;
using UnityEngine;

[Serializable]
public class Inventory_Item
{
    private string itemId;
    public Item_DataSO itemData;
    public int stackSize = 1;

    public ItemModifier[] modifiers { get; private set; }
    public ItemEffect_DataSO itemEffect;

    public int buyPrice { get; private set; }
    public float sellPrice { get; private set; }

    public Inventory_Item(Item_DataSO itemData)
    {
        itemEffect = itemData.itemEffect; // used for consumable item effect
        this.itemData = itemData; // class constructor holds the data
        modifiers = EquipmentData()?.modifiers; // get modifier, ready to get equipped by player

        itemId = itemData.itemName + " - " +
                 Guid.NewGuid(); // assign item append with unique item id to distinguish if name is same
        // for trinket modifier, since there are two, if name collide, code without id will remove twice the modifier value for single click in ui
        // since RemoveModifier calls RemoveAll
        buyPrice = itemData.itemPrice;
        sellPrice = itemData.itemPrice * .35f; // sell price should be smaller than buy price
    }

    // method to add modifiers to corresponding player properties 
    public void AddModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            var statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.AddModifier(mod.value, itemId);
        }
    }

    // method to remove corresponding modifiers from player
    public void RemoveModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            var statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.RemoveModifier(itemId); // add to player's modifier list
        }
    }

    // used to get cast item data to equipment data 
    private Equipment_DataSO EquipmentData()
    {
        if (itemData is Equipment_DataSO equipment)
            return equipment;

        return null;
    }

    // stack similar items 
    public bool CanAddStack()
    {
        return stackSize < itemData.maxStackSize;
    }

    public void AddStack()
    {
        stackSize++;
    }

    public void RemoveStack()
    {
        stackSize--;
    }

    // method to subscribe player to trigger event on player for special item effect
    public void AddItemEffect(Player player)
    {
        itemEffect?.Subscribe(player);
    }

    // method to unsubscribe item for free up memory (scriptable object stores reference, so clean up is safe)
    public void RemoveItemEffect()
    {
        itemEffect?.Unsubscribe();
    }


    // refactored from UI_ItemTooTip
    public string GetItemInfo()
    {
        var sb = new StringBuilder();
        if (itemData.itemType == ItemType.Material)
        {
            sb.AppendLine("");
            sb.AppendLine("Used for crafting");
            sb.AppendLine("");
            sb.AppendLine("");
            return sb.ToString();
        }

        // for showing consumable type item
        if (itemData.itemType == ItemType.Consumable)
        {
            sb.AppendLine("");
            sb.AppendLine(itemEffect.effectDescription);
            sb.AppendLine("");
            sb.AppendLine("");
            return sb.ToString();
        }
           
        sb.AppendLine("");

        foreach (var mod in modifiers)
        {
            // var modType = mod.statType.ToString();
            // var modValue = mod.value.ToString();
            var modType = GetStatNameByType(mod.statType); // stat name
            var modValue =
                IsPercentageStat(mod.statType) ? mod.value.ToString() + "%" : mod.value.ToString(); // stat value 
            sb.AppendLine("+ " + modValue + " " + modType);
        }

        // show tooltip for unique buff item
        if (itemEffect != null)
        {
            sb.AppendLine("");
            sb.AppendLine("Unique effect:");
            sb.AppendLine(itemEffect.effectDescription);
        }

        sb.AppendLine("");
        sb.AppendLine("");

        return sb.ToString();
    }

    // convert type to stat name for ui tool tip displaying  
    private string GetStatNameByType(StatType type)
    {
        switch (type)
        {
            case StatType.MaxHealth: return "Max Health";
            case StatType.HealthRegen: return "Health Regeneration";
            case StatType.Armor: return "Armor";
            case StatType.Evasion: return "Evasion";

            case StatType.Strength: return "Strength";
            case StatType.Agility: return "Agility";
            case StatType.Intelligence: return "Intelligence";
            case StatType.Vitality: return "Vitality";

            case StatType.AttackSpeed: return "Attack Speed";
            case StatType.Damage: return "Damage";
            case StatType.CritChance: return "Critical Chance";
            case StatType.CritPower: return "Critical Power";
            case StatType.ArmorReduction: return "Armor Reduction";

            case StatType.FireDamage: return "Fire Damage";
            case StatType.IceDamage: return "Ice Damage";
            case StatType.LightningDamage: return "Lightning Damage";

            case StatType.IceResistance: return "Ice Resistance";
            case StatType.FireResistance: return "Fire Resistance";
            case StatType.LightningResistance: return "Lightning Resistance";
            default: return "Unknown Stat";
        }
    }

    // method used for showing percentage for particular type
    private bool IsPercentageStat(StatType type)
    {
        switch (type)
        {
            case StatType.CritChance:
            case StatType.CritPower:
            case StatType.ArmorReduction:
            case StatType.IceResistance:
            case StatType.FireResistance:
            case StatType.LightningResistance:
            case StatType.AttackSpeed:
            case StatType.Evasion:
                return true;
            default:
                return false;
        }
    }
}