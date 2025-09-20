using UnityEngine;

// attached to parent of all UIs for sharing tool tip info and tree node location
public class UI : MonoBehaviour
{
    public UI_SkillToolTip skillToolTip;
    public UI_ItemToolTip itemToolTip;

    // variable used to toggle skill tree
    public UI_SkillTree skillTree;
    
    // used to display stat tooltip
    public UI_StatToolTip statToolTip;
    private bool skillTreeEnable;

    private void Awake()
    {
        itemToolTip = GetComponentInChildren<UI_ItemToolTip>(); // for displaying item tool tip
        skillToolTip =
            GetComponentInChildren<UI_SkillToolTip>(); // used in tree node for calling corresponding location related methods
        skillTree = GetComponentInChildren<UI_SkillTree>(true); // getComponent works even skill tree is disabled 
        statToolTip = GetComponentInChildren<UI_StatToolTip>();
    }

    public void ToggleSkillTreeUI()
    {
        // toggle skill tree
        skillTreeEnable = !skillTreeEnable;
        skillTree.gameObject.SetActive(skillTreeEnable);
        // disable tool tip, when skill tree is toggle off and mouse is still stay on the tool tip
        skillToolTip.ShowToolTip(false, null);
    }
}