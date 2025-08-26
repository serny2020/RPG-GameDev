using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Default Stat Setup", fileName = "Default Stat Setup")]
public class Stat_SetupSO : ScriptableObject
{
    public float agility;

    [Header("Defense - Physical Damage")] public float armor;

    public float armorReduction;

    [Header("Offense - Physical Damage")] public float attackSpeed = 1;

    public float critChance;
    public float critPower = 150;
    public float damage = 10;
    public float evasion;

    [Header("Offense - Elemental Damage")] public float fireDamage;

    [Header("Defense - Elemental Damage")] public float fireResistance;

    public float healthRegen;
    public float iceDamage;
    public float iceResistance;
    public float intelligence;
    public float lightningDamage;
    public float lightningResistance;

    [Header("Resources")] public float maxHealth = 100;

    [Header("Major Stats")] public float strength;

    public float vitality;
}