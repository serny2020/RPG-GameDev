using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Entity_Stats : MonoBehaviour
{
    public Stat_OffenseGroup offense;
    public Stat_DefenseGroup defense;
    public Stat_SetupSO defaultStatSetup; // Scriptable object for easy game property value set up
    public Stat_ResourceGroup resources; // health regen related 

    public Stat_MajorGroup major;
    // public ElementType elementType; // element related stats

    protected virtual void Awake()
    {
    }

    public AttackData GetAttackData(DamageScaleData scaleData)
    {
        return new AttackData(this, scaleData);
    }

    public float GetMaxHealth()
    {
        var baseMaxHealth = resources.maxHealth.GetValue(); // considering regen
        var bonusHp = major.vitality.GetValue() * 5;
        var finalMaxHealth = baseMaxHealth + bonusHp;
        return finalMaxHealth;
    }

    // return the points of evade
    public float GetEvasion()
    {
        var baseEvasion = defense.evasion.GetValue();
        var bonusEvasion = major.agility.GetValue() * .5f; // each agility gives 0.5% of evasion

        var totalEvasion = baseEvasion + bonusEvasion;

        var evasionCap = 85f;
        var finalEvasion = Mathf.Clamp(totalEvasion, 0, evasionCap); // limit evasion chance within 0 and 85%
        return finalEvasion;
    }

    // return damage including chance of critical damage and bool variable indicating if is critical hit 
    // scale factor used to indicate the percentage of current physical damage compared to other damages, default is 1
    public float GetPhysicalDamage(out bool isCrit, float scaleFactor = 1)
    {
        // var baseDamage = offense.damage.GetValue();
        // var bonusDamage = major.strength.GetValue();
        // var totalBaseDamage = baseDamage + bonusDamage;
        var baseDamage = GetBaseDamage(); // factor out the calculation of multiplier to the method below

        // var baseCritChance = offense.critChance.GetValue();
        // var bonusCritChance = major.agility.GetValue() * .3f; // Bonus crit chance from Agility: +0.3% per AGI
        // var critChance = baseCritChance + bonusCritChance;
        var critChance = GetCritChance();

        // var baseCritPower = offense.critPower.GetValue();
        // var bonusCritPower = major.strength.GetValue() * .5f; // Bonus crit power from Strength: +0.5% per STR
        // var critPower =
        //     (baseCritPower + bonusCritPower) /
        //     100; // Total crit power as multiplier (e.g. 150 / 100 = 1.5f - multiplier)
        var critPower = GetCritPower();

        isCrit = Random.Range(0, 100) < critChance; // one of the returning value showing if is critical hit
        // var finalDamage = isCrit ? totalBaseDamage * critPower : totalBaseDamage;
        var finalDamage = isCrit ? baseDamage * critPower : baseDamage;

        return finalDamage * scaleFactor;
    }

    // Bonus damage from Strength: +1 per STR
    public float GetBaseDamage()
    {
        return offense.damage.GetValue() + major.strength.GetValue();
    }

    //  Bonus crit chance from Agility: +0.3% per AGI 
    public float GetCritChance()
    {
        return offense.critChance.GetValue() + major.agility.GetValue() * .3f;
    }

    // Bonus crit chance from Strength: +0.5% per STR 
    public float GetCritPower()
    {
        return offense.critPower.GetValue() + major.strength.GetValue() * .5f;
    }

    // return the armor protection and considering the all protection factors 
    public float GetArmorMitigation(float armorReduction)
    {
        // var baseArmor = defense.armor.GetValue();
        // var bonusArmor = major.vitality.GetValue(); // Bonus armor from Vitality: +1 per VIT
        // var totalArmor = baseArmor + bonusArmor;
        var totalArmor = GetBaseArmor(); // refactor all calculation above to a method, easier for accessing outside

        var reductionMultiplier = Mathf.Clamp01(1 - armorReduction); // clamp the reduction value to 0 and 1

        var effectiveArmor = totalArmor * reductionMultiplier; // apply armor reduciton

        var mitigation = effectiveArmor / (effectiveArmor + 100); // mitigation percentage 
        var mitigationCap = .85f; // Max mitigation will be capped at 85%

        var finalMitigation = Mathf.Clamp(mitigation, 0, mitigationCap);

        return finalMitigation;
    }

    // Bonus armor from Vitality: +1 per VIT 
    public float GetBaseArmor()
    {
        return defense.armor.GetValue() + major.vitality.GetValue();
    }

    // armor reduction from particular type of attacks 
    public float GetArmorReduction()
    {
        var finalReduction = offense.armorReduction.GetValue() / 100;
        return finalReduction;
    }

    // return the damages from elemental properties and highest type of element causing the damage 
    // scaleFactor is the percentage of elemental damage compared to other damages 
    public float GetElementalDamage(out ElementType element, float scaleFactor = 1)
    {
        var fireDamage = offense.fireDamage.GetValue();
        var iceDamage = offense.iceDamage.GetValue();
        var lightningDamage = offense.lightningDamage.GetValue();
        var bonusElementalDamage = major.intelligence.GetValue(); // Bonus elemental damage from Intelligence +1 per INT


        // final basic elemental damage: take the highest damage among all damages 
        var highestDamage = fireDamage;
        element = ElementType.Fire; // output of element damage which is the highest value among all elemental damages 

        if (iceDamage > highestDamage)
        {
            highestDamage = iceDamage;
            element = ElementType.Ice;
        }

        if (lightningDamage > highestDamage)
        {
            highestDamage = lightningDamage;
            element = ElementType.Lightning;
        }

        if (highestDamage <= 0)
        {
            element = ElementType.None;
            return 0;
        }

        // elemental damage bonus
        // var bonusFire = fireDamage == highestDamage ? 0 : fireDamage * .5f;
        // var bonusIce = iceDamage == highestDamage ? 0 : iceDamage * .5f;
        // var bonusLightning = lightningDamage == highestDamage ? 0 : lightningDamage * .5f;        
        var bonusFire = element == ElementType.Fire ? 0 : fireDamage * .5f;
        var bonusIce = element == ElementType.Ice ? 0 : iceDamage * .5f;
        var bonusLightning = element == ElementType.Lightning ? 0 : lightningDamage * .5f;

        var weakerElementsDamage = bonusFire + bonusIce + bonusLightning;

        var finalDamage = highestDamage + weakerElementsDamage + bonusElementalDamage;

        return finalDamage * scaleFactor;
    }

    // return the percentage resistance against the element damage
    public float GetElementalResistance(ElementType element)
    {
        float baseResistance = 0;
        var bonusResistance = major.intelligence.GetValue() * .5f; // Bonus resistance from Intelligence: +0.5% per INT

        switch (element)
        {
            case ElementType.Fire:
                baseResistance = defense.fireRes.GetValue();
                break;
            case ElementType.Ice:
                baseResistance = defense.iceRes.GetValue();
                break;
            case ElementType.Lightning:
                baseResistance = defense.lightningRes.GetValue();
                break;
        }

        var resistance = baseResistance + bonusResistance;
        var resistanceCap = 75f; // Resistance will be capped at 75%
        var finalResistance = Mathf.Clamp(resistance, 0, resistanceCap) / 100; // Convert value into 0 to 1 multiplier

        return finalResistance;
    }

    // return the stat object depending on enum input type 
    // OPTIMIZATION: constant time look up 
    public Stat GetStatByType(StatType type)
    {
        switch (type)
        {
            case StatType.MaxHealth: return resources.maxHealth;
            case StatType.HealthRegen: return resources.healthRegen;

            case StatType.Strength: return major.strength;
            case StatType.Agility: return major.agility;
            case StatType.Intelligence: return major.intelligence;
            case StatType.Vitality: return major.vitality;

            case StatType.AttackSpeed: return offense.attackSpeed;
            case StatType.Damage: return offense.damage;
            case StatType.CritChance: return offense.critChance;
            case StatType.CritPower: return offense.critPower;
            case StatType.ArmorReduction: return offense.armorReduction;

            case StatType.FireDamage: return offense.fireDamage;
            case StatType.IceDamage: return offense.iceDamage;
            case StatType.LightningDamage: return offense.lightningDamage;

            case StatType.Armor: return defense.armor;
            case StatType.Evasion: return defense.evasion;

            case StatType.IceResistance: return defense.iceRes;
            case StatType.FireResistance: return defense.fireRes;
            case StatType.LightningResistance: return defense.lightningRes;

            default: // no stat type is found
                Debug.LogWarning($"StatType {type} not implemented yet.");
                return null;
        }
    }

    // sycn data from SetupSO to current entity stat variable
    [ContextMenu("Update Default Stats Setup")]
    public void ApplyDefaultStatSetup()
    {
        if (defaultStatSetup == null)
        {
            Debug.Log("No default stat setup assigned");
            return;
        }

        resources.maxHealth.SetBaseValue(defaultStatSetup.maxHealth);
        resources.healthRegen.SetBaseValue(defaultStatSetup.healthRegen);

        major.strength.SetBaseValue(defaultStatSetup.strength);
        major.agility.SetBaseValue(defaultStatSetup.agility);
        major.intelligence.SetBaseValue(defaultStatSetup.intelligence);
        major.vitality.SetBaseValue(defaultStatSetup.vitality);

        offense.attackSpeed.SetBaseValue(defaultStatSetup.attackSpeed);
        offense.damage.SetBaseValue(defaultStatSetup.damage);
        offense.critChance.SetBaseValue(defaultStatSetup.critChance);
        offense.critPower.SetBaseValue(defaultStatSetup.critPower);
        offense.armorReduction.SetBaseValue(defaultStatSetup.armorReduction);

        offense.iceDamage.SetBaseValue(defaultStatSetup.iceDamage);
        offense.fireDamage.SetBaseValue(defaultStatSetup.fireDamage);
        offense.lightningDamage.SetBaseValue(defaultStatSetup.lightningDamage);

        defense.armor.SetBaseValue(defaultStatSetup.armor);
        defense.evasion.SetBaseValue(defaultStatSetup.evasion);

        defense.iceRes.SetBaseValue(defaultStatSetup.iceResistance);
        defense.fireRes.SetBaseValue(defaultStatSetup.fireResistance);
        defense.lightningRes.SetBaseValue(defaultStatSetup.lightningResistance);
    }
}