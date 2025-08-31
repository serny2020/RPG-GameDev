using UnityEngine;

public class UI_SkillTree : MonoBehaviour
{
    [SerializeField] private int skillPoints;
    [SerializeField] private UI_TreeConnectHandler[] parentNodes;
    public Player_SkillManager skillManager {
        get;
        private set;
    }

    private void Awake()
    {
        // get the player_SkillManager component from player
        skillManager = FindAnyObjectByType<Player_SkillManager>();
    }

    private void Start()
    {
        UpdateAllConnections(); // ensure child node is attached to parent when game started 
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
    }

    [ContextMenu("Reset Skill Tree")]
    public void ResetSkills()
    {
        // iterate all children under the current root (flattened list of children nodes)
        // and call refound to add back points
        var skillNodes = GetComponentsInChildren<UI_TreeNode>();
        foreach (var node in skillNodes) node.Refound();
    }
}