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

        return baseHp + bonusHp;
    }

    // return the points of evade
    public float GetEvasion()
    {
        var baseEvasion = defense.evasion.GetValue();
        var bonusEvasion = major.agility.GetValue() * .5f; // each agility gives 0.5% of evasion

        float totalEvasion =  baseEvasion + bonusEvasion;

        float evasionCap = 85f;
        float finalEvasion = Mathf.Clamp(totalEvasion,0,evasionCap); // limit evasion chance within 0 and 85%
        return finalEvasion;
    }
}