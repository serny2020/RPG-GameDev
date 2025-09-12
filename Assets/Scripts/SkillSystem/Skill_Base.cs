using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    [Header("General details")] [SerializeField]
    protected float cooldown;

    [SerializeField] protected SkillType skillType; // base skill
    [SerializeField] protected SkillUpgradeType upgradeType; // child branch of base skill

    private float lastTimeUsed;

    public Player_SkillManager
        skillManager { get; private set; } // sharing skill among different skill base (shard dashing)

    public Player player { get; private set; }
    public DamageScaleData damageScaleData { get; private set; } // class holds all kinds of damage factors 

    protected virtual void Awake()
    {
        skillManager = GetComponentInParent<Player_SkillManager>();
        player = GetComponentInParent<Player>(); // get the player object
        lastTimeUsed = lastTimeUsed - cooldown; // reset cooldown on awake to allow use skills immediately 
        damageScaleData = new DamageScaleData();
    }

    // method to check if this skill is locked
    public virtual void TryUseSkill()
    {
    }

    // change to different branches of upgrade skill type for the base skill type
    public void SetSkillUpgrade(UpgradeData upgrade)
    {
        upgradeType = upgrade.upgradeType; // update sub-type
        cooldown = upgrade.cooldown; // update cooldown 
        damageScaleData = upgrade.damageScaleData; // get damage factors 
        ResetCooldown(); // reset cooldown in the root here
        // to avoid conflict since domain expansion shared cooldown variable with other skills (shard's cooldown) 
    }

    // used by base skill to help switch different upgrade
    protected bool Unlocked(SkillUpgradeType upgradeCheck)
    {
        return upgradeType == upgradeCheck;
    }

    // method to check if cool down is finished 
    public virtual bool CanUseSkill()
    {
        if (upgradeType == SkillUpgradeType.None)
            return false; // block the usage if upgrade is locked
        if (OnCooldown())
        {
            Debug.Log("On cooldown");
            return false;
        }

        return true;
    }

    // method of checking cooldown time
    protected bool OnCooldown()
    {
        // check if cooldown time is reached
        return Time.time < lastTimeUsed + cooldown;
    }

    // start timing of cool down
    public void SetSkillOnCooldown()
    {
        lastTimeUsed = Time.time;
    }

    // method to reduce skill cool down time
    public void ReduceCooldownBy(float cooldownReduction)
    {
        lastTimeUsed = lastTimeUsed + cooldownReduction;
    }

    // used to reset cooldown
    // since domain expansion used shard and there might be a conflict 
    public void ResetCooldown()
    {
        lastTimeUsed = Time.time - cooldown;
    }
}