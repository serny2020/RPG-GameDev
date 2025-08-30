using UnityEngine;

public class Player_SkillManager : MonoBehaviour
{
    public Skill_Dash dash { get; private set; }

    // get all the child component relating to skill sets
    private void Awake()
    {
        dash = GetComponentInChildren<Skill_Dash>();
        ;
    }
}