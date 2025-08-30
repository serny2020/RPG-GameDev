using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    [Header("General details")] [SerializeField]
    private float cooldown;

    private float lastTimeUsed;

    protected virtual void Awake()
    {
        lastTimeUsed = lastTimeUsed -  cooldown; // reset cooldown on awake to allow use skills immediately 
    }
    // method to check if cool down is finished 
    public bool CanUseSkill()
    {
        if (OnCooldown())
        {
            Debug.Log("On cooldown");
            return false;
        }

        return true;
    }

    // method of checking cooldown time
    private bool OnCooldown()
    {
        return Time.time < lastTimeUsed + cooldown;
    }

    // start timing of cool down
    public void SetSkillOnCooldown()
    {
        lastTimeUsed = Time.time;
    }

    public void ResetCooldownBy(float cooldownReduction)
    {
        lastTimeUsed = lastTimeUsed + cooldownReduction;
    }

    public void ResetCooldown()
    {
        lastTimeUsed = Time.time;
    }
}