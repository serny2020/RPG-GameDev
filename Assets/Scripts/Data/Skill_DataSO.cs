using System;
using UnityEngine;

// centralized data management system, value are set in unity ui
[CreateAssetMenu(menuName = "RPG Setup/Skill Data", fileName = "Skill data -")]
public class Skill_DataSO : ScriptableObject
{
    [Header("Skill description")] public string displayName;

    [TextArea] public string description;

    public Sprite icon;

    [Header("Cost & Upgrade")] public int cost;

    public bool unlockedByDefault; // unlock the node in unity ui
    public SkillType skillType;
    public UpgradeData upgradeData; // all the damage types and corresponding factors 
}

// encapsulation of all the skill data 
// appeared as toggle section in unity ui
[Serializable]
public struct UpgradeData
{
    public SkillUpgradeType upgradeType;
    public float cooldown; // cooldown time for different upgrade
    public DamageScaleData damageScaleData; // class holding damage coefficients 
}