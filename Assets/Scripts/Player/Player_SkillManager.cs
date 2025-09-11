using UnityEngine;

public class Player_SkillManager : MonoBehaviour
{
    public Skill_Dash dash { get; private set; }
    public Skill_Shard shard { get; private set; }

    public Skill_SwordThrow swordThrow { get; private set; }

    public Skill_TimeEcho timeEcho { get; private set; }
    private Skill_Base[] allSkills; // array of all skills used for wisp heal to reduce cooldown

    public Skill_DomainExpansion domainExpansion { get; private set; }

    // get all the child component relating to skill sets
    private void Awake()
    {
        dash = GetComponentInChildren<Skill_Dash>();
        shard = GetComponentInChildren<Skill_Shard>();
        swordThrow = GetComponentInChildren<Skill_SwordThrow>(); // get the all the sword throw calculations 
        timeEcho = GetComponentInChildren<Skill_TimeEcho>(); // get time echo skill
        allSkills = GetComponentsInChildren<Skill_Base>(); // get all skills for restoring cooldown 

        domainExpansion = GetComponentInChildren<Skill_DomainExpansion>();
    }

    // used in TreeNode to unlock corresponding skill
    public Skill_Base GetSkillByType(SkillType type)
    {
        switch (type)
        {
            case SkillType.Dash: return dash;
            case SkillType.TimeShard: return shard;
            case SkillType.SwordThrow: return swordThrow;
            case SkillType.TimeEcho: return timeEcho;
            case SkillType.DomainExpansion: return domainExpansion;

            default:
                Debug.Log($"Skill type {type} not implemented yet");
                return null;
        }
    }

    // used by wisp heal to reduce cooldown for all skills
    public void ReduceAllSkillCooldownBy(float amount)
    {
        foreach (var skill in allSkills) skill.ReduceCooldownBy(amount);
    }
}