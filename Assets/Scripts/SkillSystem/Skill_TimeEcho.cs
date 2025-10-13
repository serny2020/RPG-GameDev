using UnityEngine;

public class Skill_TimeEcho : Skill_Base
{
    [SerializeField] private GameObject timeEchoPrefab;
    [SerializeField] private float timeEchoDuration;

    [Header("Attack Upgrades")] [SerializeField]
    private int maxAttack = 3; // number of attack combo 

    [SerializeField] private float duplicateChance = 0.3f;
    
    [Header("Heal wisp Upgrades")]
    [SerializeField] private float damagePercentHealed = 0.3f;
    [SerializeField] private float cooldownReducedInSeconds;

    public float GetTimeEchoDuration()
    {
        return timeEchoDuration;
    }

    public override void TryUseSkill()
    {
        if (CanUseSkill() == false) return;

        CreateTimeEcho();
        SetSkillOnCooldown();
    }

    // create instance of player
    // targetPosition is optional parameter default set to transform.position
    public void CreateTimeEcho(Vector3? targetPosition = null)
    {
        var
            position = targetPosition ??
                       transform
                           .position; // use targetPosition passed to this function; otherwise use transform.position
        // create shadow instance at the position of target  
        var timeEcho = Instantiate(timeEchoPrefab, position, Quaternion.identity);
        timeEcho.GetComponent<SkillObject_TimeEcho>().SetupEcho(this);
    }

    // method returns number of combo attack based on upgraded skill
    public int GetMaxAttacks()
    {
        if (upgradeType == SkillUpgradeType.TimeEcho_SingleAttack ||
            upgradeType == SkillUpgradeType.TimeEcho_ChanceToMultiply)
            return 1; // chance to multiply only play the first combo attack

        if (upgradeType == SkillUpgradeType.TimeEcho_MultiAttack) return maxAttack;

        return 0;
    }


    public float GetDuplicateChance()
    {
        if (upgradeType != SkillUpgradeType.TimeEcho_ChanceToMultiply)
            return 0;
        return duplicateChance;
    }

    // method to check if healing wisp is unlocked
    public bool ShouldBeWisp()
    {
        return upgradeType == SkillUpgradeType.TimeEcho_Healwisp
               || upgradeType == SkillUpgradeType.TimeEcho_Cleansewisp
               || upgradeType == SkillUpgradeType.TimeEcho_CooldownWisp;
    }

    // method check if healing wisp is upgraded
    public float GetPercentOfDamageHealed()
    {
        if (ShouldBeWisp() == false) return 0;
        return damagePercentHealed;
    }
    
    // method check if reduce cool down of wisp is upgraded
    public float GetCooldownReduceInSeconds()
    {
        if (upgradeType != SkillUpgradeType.TimeEcho_CooldownWisp)
            return 0;
        return cooldownReducedInSeconds;
    }

    // method check if cleanse of wisp is upgraded
    public bool CanRemoveNegativeEffects()
    {
        return upgradeType == SkillUpgradeType.TimeEcho_Cleansewisp;
    }
}