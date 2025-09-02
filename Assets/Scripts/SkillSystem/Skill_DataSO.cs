using System;
using UnityEngine;

// centralized data management system, value are set in unity ui
[CreateAssetMenu(menuName = "RPG Setup/Skill Data", fileName = "Skill data -")]
public class Skill_DataSO : ScriptableObject
{
    public int cost;
    public bool unlockedByDefault; // unlock the node in unity ui
    public SkillType skillType;
    public UpgradeData upgradeData; // all the damage types and corresponding factors 

    [Header("Skill description")] public string displayName;

    [TextArea] public string description;

    public Sprite icon;
}

// encapsulation of all the skill data 
[Serializable]
public struct UpgradeData
{
    public SkillUpgradeType upgradeType;
    public float cooldown; // cooldown time for different upgrade
    public DamageScaleData damageScaleData; // class holding damage coefficients 
}