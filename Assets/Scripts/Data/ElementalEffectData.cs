using System;

// class with value set up for elemental effects 
[Serializable]
public class ElementalEffectData
{
    public float burnDamage;

    public float burnDuration;
    public float chillDuration;
    public float chillSlowMultiplier;
    public float shockCharge;
    public float shockDamage;

    public float shockDuration;

    public ElementalEffectData(Entity_Stats entityStats, DamageScaleData damageScale)
    {
        chillDuration = damageScale.chillDuration;
        chillSlowMultiplier = damageScale.chillSlowMultiplier;

        burnDuration = damageScale.burnDuration;
        burnDamage = entityStats.offense.fireDamage.GetValue() * damageScale.burnDamageScale;

        shockDuration = damageScale.shockDuration;
        shockDamage = entityStats.offense.lightningDamage.GetValue() * damageScale.shockDamageScale;
        shockCharge = damageScale.shockCharge;
    }
}