using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

public class UI_SkillToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI skillName;
    [SerializeField] private TextMeshProUGUI skillDescription;
    [SerializeField] private TextMeshProUGUI skillRequirements;
    [SerializeField] private TextMeshProUGUI skillCooldown;


    [Space] [SerializeField] private string metConditionHex; // hex code for color that meet requirement
    [SerializeField] private string notMetConditionHex; // hex code for color that not meet requirement
    [SerializeField] private string importantInfoHex; // hex code color for prerequisite
    [SerializeField] private string lockedSkillText = "You've taken a different path - this skill is now locked";
    [SerializeField] private Color exampleColor; // displaying color panel for picking hex code 
    private UI_SkillTree skillTree; // skill tree object for displaying tool tips 
    private Coroutine textEffectCo; // for blinking effect
    private UI ui; // to get UI_SkillTree 

    protected override void Awake()
    {
        base.Awake();
        ui = GetComponentInParent<UI>();
        // skillTree =
        // GetComponentInParent<UI_SkillTree>(); // get the root of skill tree used for manage current node's predecessor and ancestor  
        skillTree = ui.GetComponentInChildren<UI_SkillTree>(true);
    }

    public override void ShowToolTip(bool show, RectTransform targetRect)
    {
        base.ShowToolTip(show, targetRect); // method from parent 
    }

    // overload method from parent
    // UI_TreeNode object contains (scriptable object-Skill_DataSO) that is centralized data management needed to show in tool tips
    // 
    // public void ShowToolTip(bool show, RectTransform targetRect, UI_TreeNode node)
    public void ShowToolTip(bool show, RectTransform targetRect, Skill_DataSO skillData, UI_TreeNode node)
    {
        base.ShowToolTip(show, targetRect); // method from parent 

        // fill up the text from scriptable object
        if (show == false) return;
        // skillName.text = node.skillData.displayName;
        // skillDescription.text = node.skillData.description;
        // skillCooldown.text = "Cooldown: " + node.skillData.upgradeData.cooldown + " s.";        
        if (show == false) return;
        skillName.text = skillData.displayName;
        skillDescription.text = skillData.description;
        skillCooldown.text = "Cooldown: " + skillData.upgradeData.cooldown + " s.";
        
        // for skill slot ui, if there is nothing lock in current slot, don't show tooltip
        if (node == null)
        {
            skillRequirements.text = ""; // show nothing in tooltip
            return;
        }

        var skillLockedText = $"<color={importantInfoHex}>{lockedSkillText}</color>";
        var requirements = node.isLocked
            ? skillLockedText // display the locked text with importantInfoHex format, explaining why can't lock this skill
            : GetRequirements(node.skillData.cost, node.neededNodes, node.conflictNodes);

        // skillRequirements.text = "Requirements: \n"
        //                          + " -" + node.skillData.cost + " skill point.";
        skillRequirements.text = requirements;
    }

    private string GetRequirements(int skillCost, UI_TreeNode[] neededNodes, UI_TreeNode[] conflictNodes)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Requirements:");

        var costColor = skillTree.EnoughSkillPoints(skillCost) ? metConditionHex : notMetConditionHex;

        sb.AppendLine($"<color={costColor}>- {skillCost} skill point(s) </color>"); // display points needed

        foreach (var node in neededNodes)
        {
            if (node == null) continue; // avoid null ptr reference, skip node if no reference is attached
            // display prerequisite nodes 
            var nodeColor = node.isUnlocked ? metConditionHex : notMetConditionHex;
            sb.AppendLine($"<color={nodeColor}>- {node.skillData.displayName}</color>");
        }

        // displaying conflict nodes
        if (conflictNodes.Length <= 0) return sb.ToString(); // check if there is any conflicting nodes
        sb.AppendLine(); // space
        // warning for player of locking others if taking this path
        sb.AppendLine($"<color={importantInfoHex}>Locks out: </color>");
        foreach (var node in conflictNodes)
        {
            if (node == null) continue; // avoid null ptr reference, skip node if no reference is attached
            sb.AppendLine($"<color={importantInfoHex}>- {node.skillData.displayName} </color>");
        }

        return sb.ToString();
    }


    // coroutine to display blinking effect of text
    private IEnumerator TextBlinkEffectCo(TextMeshProUGUI text, float blinkInterval, int blinkCount)
    {
        for (var i = 0; i < blinkCount; i++)
        {
            text.text = GetColoredText(notMetConditionHex, lockedSkillText);
            yield return new WaitForSeconds(blinkInterval); //display text in notMetCondition format

            text.text = GetColoredText(importantInfoHex, lockedSkillText);
            yield return new WaitForSeconds(blinkInterval); //display original text format
        }
    }

    public void LockedSkillEffect()
    {
        // if (textEffectCo != null)
        //     StopCoroutine(textEffectCo); // more consistent coroutine display if fired effect multiple times
        StopLockedSkillEffect();
        textEffectCo = StartCoroutine(TextBlinkEffectCo(skillRequirements, .15f, 3));
    }
    
    public void StopLockedSkillEffect()
    {
        if (textEffectCo != null)
            StopCoroutine(textEffectCo);
    }
}