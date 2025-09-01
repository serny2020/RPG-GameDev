using System;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Skill Data", fileName = "Skill data -")]
public class Skill_DataSO : ScriptableObject
{
    public int cost;
    public bool unlockedByDefault; // unlock the node in unity ui
    public SkillType skillType;
    public UpgradeData upgradeData;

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
}