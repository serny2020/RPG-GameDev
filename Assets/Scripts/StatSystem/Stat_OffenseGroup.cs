using System;

[Serializable]
public class Stat_OffenseGroup
{
    public Stat attackSpeed;

    // physical defense
    public Stat armorReduction;
    public Stat critChance;

    public Stat critPower;


    public Stat damage;

    // Elemental resistance
    public Stat fireDamage;
    public Stat iceDamage;
    public Stat lightningDamage;
}