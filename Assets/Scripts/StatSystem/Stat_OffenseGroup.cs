using System;

[Serializable]
public class Stat_OffenseGroup
{
    public Stat attackSpeed;

    // physical defense
    public Stat damage;
    public Stat critPower;
    public Stat armorReduction;
    public Stat critChance;


    // Elemental resistance
    public Stat fireDamage;
    public Stat iceDamage;
    public Stat lightningDamage;
}