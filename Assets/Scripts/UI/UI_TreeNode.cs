using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_TreeNode : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [Header("skill details")] [SerializeField]
    public Skill_DataSO skillData; // scriptable object, (data center management, setup in unity ui)

    [SerializeField] private string skillName; // for development in unity UI

    [SerializeField] private Image skillIcon; // for visual feedback 

    // [SerializeField] private Color skillLockedColor; // color for locked skill. Now use the hex code below instead 
    [SerializeField] private string lockedColorHex = "#9F9797";


    [Header("Unlock details")] public UI_TreeNode[] neededNodes;

    public UI_TreeNode[] conflictNodes;

    // variable to show if skill is lock
    public bool isUnlocked;
    public bool isLocked;
    [SerializeField] private int skillCost; // debugging info for skill points
    private Color lastColor; // color before hovering 
    private RectTransform rect; // get the current tree node location
    private UI_SkillTree skillTree; // skill tree root manage all the points
    private UI ui; // parent script sharing tool tip methods


    private void Awake()
    {
        ui = GetComponentInParent<UI>(); // fetching tool tips methods in UI_ToolTip
        rect = GetComponent<RectTransform>(); // get the tree node location
        skillTree = GetComponentInParent<UI_SkillTree>();

        UpdateIconColor(GetColorByHex(lockedColorHex)); // default skill icons are locked 
        // UpdateIconColor(skillLockedColor); // default skill icons are locked 
    }

    // update the member variable from scriptable object
    private void OnValidate()
    {
        if (skillData == null) return;
        skillName = skillData.displayName;
        skillIcon.sprite = skillData.icon;
        skillCost = skillData.cost; // reflecting value from skillData scriptable object in unity ui
        gameObject.name = "UI_TreeNode_" + skillData.displayName;
    }


    public void OnPointerDown(PointerEventData eventData)
    {
        if (CanBeUnlocked()) Unlock();
        else Debug.Log("Can't unlock");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(true, rect, this); // show tool tip at current rect location
        if (isUnlocked ==
            false)
            // only highlight if icon is locked,
            // since unlock function use UpdateIconColor that use the last highlight (gray) color
            UpdateIconColor(Color.white * .9f); // set color to highlight color
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(false, rect); // remove tool tip at current rect location
        if (isUnlocked == false)
            // only highlight if icon is locked
            UpdateIconColor(lastColor); // set to previous color
    }

    private void Unlock()
    {
        isUnlocked = true;
        UpdateIconColor(Color.white); // bright background indicating unlock

        skillTree.RemoveSkillPoints(skillData.cost); // cost of skill points
        LockConflictNodes(); // lock nodes that is conflict with this
    }


    // each skill node can be visited only once
    private bool CanBeUnlocked()
    {
        if (isLocked || isUnlocked) return false;
        if (skillTree.EnoughSkillPoints(skillData.cost) == false)
            return false; // can't unlock if not enough skill points

        foreach (var node in neededNodes)
            // ensure all prerequisite is met
            if (node.isUnlocked == false)
                return false;

        foreach (var node in conflictNodes)
            // ensure no conflict nodes
            if (node.isUnlocked)
                return false;

        return true;
    }

    private void UpdateIconColor(Color color)
    {
        if (skillIcon == null) return; // avoid null pointer reference 
        lastColor = skillIcon.color; // store the color before hovering
        skillIcon.color = color; // set to new color
    }

    // used to convert hex code to Color object
    private Color GetColorByHex(string hexNumber)
    {
        ColorUtility.TryParseHtmlString(hexNumber, out var color);
        return color;
    }

    // lock all conflicting nodes
    private void LockConflictNodes()
    {
        foreach (var node in conflictNodes)
            node.isLocked = true;
    }
}