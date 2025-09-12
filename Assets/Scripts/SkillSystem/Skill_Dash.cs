using UnityEngine;

public class Skill_Dash : Skill_Base
{
    // method to simulate the upgrade of skill creating on start
    public void OnStartEffect()
    {
        if (Unlocked(SkillUpgradeType.Dash_CloneOnStart) || Unlocked(SkillUpgradeType.Dash_CloneOnStartAndArrival))
            // upgrade on clone
            CreateClone();
        if (Unlocked(SkillUpgradeType.Dash_ShardOnStart) || Unlocked(SkillUpgradeType.Dash_ShardOnStartAndArrival))
            // upgrade on shard
            CreateShard();
    }

    // method that simulate the upgrade of skill creating on start and arrival  
    public void OnEndEffect()
    {
        if (Unlocked(SkillUpgradeType.Dash_CloneOnStartAndArrival)) CreateClone();
        if (Unlocked(SkillUpgradeType.Dash_ShardOnStartAndArrival)) CreateShard();
    }

    /*
     * Different dash upgrade
     */
    private void CreateShard()
    {
        // skill manager shard create shard
        skillManager.shard.CreateRawShard();
    }

    private void CreateClone()
    {
        // skill manager clone create clone
        skillManager.timeEcho.CreateTimeEcho();
    }
}