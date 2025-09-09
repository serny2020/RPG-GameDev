using UnityEngine;

public class Skill_TimeEcho : Skill_Base
{
    [SerializeField] private GameObject timeEchoPrefab;
    [SerializeField] private float timeEchoDuration;

    [Header("Attack Upgrades")] [SerializeField]
    private int maxAttack = 3; // number of attack combo 

    [SerializeField] private float duplicateChance = 0.3f;

    public float GetTimeEchoDuration()
    {
        return timeEchoDuration;
    }

    public override void TryUseSkill()
    {
        if (CanUseSkill() == false) return;

        CreateTimeEcho();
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
}