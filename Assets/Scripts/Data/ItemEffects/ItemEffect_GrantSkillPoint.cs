using UnityEngine;

// class to give player skill points 
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item effect/Grand skill point",
    fileName = "Item effect data - Grant Skill Point")]
public class ItemEffect_GrantSkillPoint : ItemEffect_DataSO
{
    [SerializeField] private int pointsToAdd;

    public override void ExecuteEffect()
    {
        var ui = FindFirstObjectByType<UI>();
        ui.skillTreeUI.AddSkillPoints(pointsToAdd); // add skill points to player
    }
}