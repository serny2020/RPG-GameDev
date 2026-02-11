using TMPro;
using UnityEngine;

public class UI_SkillTree : MonoBehaviour
{
    [SerializeField] private int skillPoints;
    [SerializeField] private UI_TreeConnectHandler[] parentNodes;
    private UI_TreeNode[] allTreeNodes;
    [SerializeField] private TextMeshProUGUI skillPointsText; // for displaying skill points in ui
    public Player_SkillManager skillManager { get; private set; }

    private void Start()
    {
        UpdateAllConnections(); // ensure child node is attached to parent when game started 
        UpdateSkillPointsUI(); // display skill points
    }

    private void UpdateSkillPointsUI()
    {
        skillPointsText.text = skillPoints.ToString();
    }

    // get skill tree node and init skill slot ui
    public void UnlockDefaultSkills()
    {
        allTreeNodes = GetComponentsInChildren<UI_TreeNode>(true); // get skill tree node ignoring if active 
        // get the player_SkillManager component from player (refactored from awake.
        // this will be used by ui in start method so all things used in UI_skillTree is still init before their usage)
        skillManager = FindAnyObjectByType<Player_SkillManager>();


        foreach (var node in allTreeNodes)
            // init skill slot ui with all skill tree node
            node.UnlockDefaultSkill();
    }

    public bool EnoughSkillPoints(int cost)
    {
        return skillPoints >= cost;
        // check if skill point is enough
    }

    public void RemoveSkillPoints(int cost)
    {
        skillPoints -= cost;
        // cost of skill points
        UpdateSkillPointsUI(); // update skill points in ui
    }

    // update position of all child nodes
    [ContextMenu("Update All Connections")]
    public void UpdateAllConnections()
    {
        // since all child node's location is set relative to its parent in UpdateAllConnections method
        // calling that method will update location of all the child nodes 
        foreach (var node in
                 parentNodes)
            node.UpdateAllConnections(); // update location here instead of inside TreeConnectHandler UpdateConnection method
        // to avoid error on infinite loop if parent connect to child and child also link back to parent
    }

    // restore skill points 
    public void AddSkillPoints(int points)
    {
        skillPoints = skillPoints + points;
        UpdateSkillPointsUI(); // update skill points in ui
    }

    [ContextMenu("Reset Skill Tree")]
    public void RefundAllSkills()
    {
        // iterate all children under the current root (flattened list of children nodes)
        // and call refound to add back points
        var skillNodes = GetComponentsInChildren<UI_TreeNode>();
        foreach (var node in skillNodes) node.Refound();
    }
}