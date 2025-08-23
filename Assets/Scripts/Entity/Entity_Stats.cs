using UnityEngine;

public class Entity_Stats : MonoBehaviour
{
    public Stat maxHealth;
    public Stat_MajorGroup major;
    public Stat_DefenseGroup defense;
    public Stat_OffenseGroup offense;

    public float GetMaxHealth()
    {
        var baseHp = maxHealth.GetValue();
        var bonusHp = major.vitality.GetValue() * 5;
        var finalMaxHealth = baseHp + bonusHp;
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
    public float GetPhysicalDamage(out bool isCrit)
    {
        var baseDamage = offense.damage.GetValue();
        var bonusDamage = major.strength.GetValue();
        var totalBaseDamage = baseDamage + bonusDamage;

        var baseCritChance = offense.critChance.GetValue();
        var bonusCritChance = major.agility.GetValue() * .3f; // Bonus crit chance from Agility: +0.3% per AGI
        var critChance = baseCritChance + bonusCritChance;

        var baseCritPower = offense.critPower.GetValue();
        var bonusCritPower = major.strength.GetValue() * .5f; // Bonus crit power from Strength: +0.5% per STR
        var critPower =
            (baseCritPower + bonusCritPower) /
            100; // Total crit power as multiplier (e.g. 150 / 100 = 1.5f - multiplier)

        isCrit = Random.Range(0, 100) < critChance; // one of the returning value showing if is critical hit
        var finalDamage = isCrit ? totalBaseDamage * critPower : totalBaseDamage;

        return finalDamage;
    }

    // return the armor protection and considering the all protection factors 
    public float GetArmorMitigation(float armorReduction)
    {
        var baseArmor = defense.armor.GetValue();
        var bonusArmor = major.vitality.GetValue(); // Bonus armor from Vitality: +1 per VIT
        var totalArmor = baseArmor + bonusArmor;

        var reductionMultiplier = Mathf.Clamp01(1 - armorReduction); // clamp the reduction value to 0 and 1

        var effectiveArmor = totalArmor * reductionMultiplier; // apply armor reduciton

        var mitigation = effectiveArmor / (effectiveArmor + 100); // mitigation percentage 
        var mitigationCap = .85f; // Max mitigation will be capped at 85%

        var finalMitigation = Mathf.Clamp(mitigation, 0, mitigationCap);

        return finalMitigation;
    }

    // armor reduction again particular type of attacks 
    public float GetArmorReduction()
    {
        var finalReduction = offense.armorReduction.GetValue() / 100;
        return finalReduction;
    }
}