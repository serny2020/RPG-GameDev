using UnityEngine;

public class Player_SkillManager : MonoBehaviour
{
    public Skill_Dash dash { get; private set; }
    public Skill_Shard shard { get; private set; }

    public Skill_SwordThrow swordThrow { get; private set; }
    
    public Skill_TimeEcho timeEcho { get; private set; }

    // get all the child component relating to skill sets
    private void Awake()
    {
        dash = GetComponentInChildren<Skill_Dash>();
        shard = GetComponentInChildren<Skill_Shard>();
        swordThrow = GetComponentInChildren<Skill_SwordThrow>(); // get the all the sword throw calculations 
        timeEcho = GetComponentInChildren<Skill_TimeEcho>(); // get time echo skill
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

            default:
                Debug.Log($"Skill type {type} not implemented yet");
                return null;
        }
    }
}