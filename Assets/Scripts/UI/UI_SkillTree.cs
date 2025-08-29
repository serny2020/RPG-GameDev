using UnityEngine;

public class UI_SkillTree : MonoBehaviour
{
    public int skillPoints;

    public bool EnoughSkillPoints(int cost)
    {
        return skillPoints >= cost;
        // check if skill point is enough
    }

    public void RemoveSkillPoints(int cost)
    {
        skillPoints -= cost;
        // cost of skill points
    }
}