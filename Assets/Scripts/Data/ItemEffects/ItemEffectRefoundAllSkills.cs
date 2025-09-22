using UnityEngine;

// class define the behavior of consumable item that refound all skill points
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item effect/Refund all skills",
    fileName = "Item effect data - Refund all skills")]
public class ItemEffectRefundAllSkills : ItemEffect_DataSO
{
    public override void ExecuteEffect()
    {
        // UI_SkillTree skillTree = FindFirstObjectByType<UI_SkillTree>();
        // skillTree.RefoundAllSkills(); // reset all skill points
        var ui = FindFirstObjectByType<UI>(); // since skill tree might be inactive, use ui instead (always active)
        // alternative use FindObjectsInactive.Include
        // UI_SkillTree skillTree = FindFirstObjectByType<UI_SkillTree>(FindObjectsInactive.Include);
        ui.skillTreeUI.RefundAllSkills();
    }
}