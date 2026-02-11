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

    private UI_TreeConnectHandler connectHandler; // for reset the color of connection line
    private Color lastColor; // color before hovering 
    private RectTransform rect; // get the current tree node location
    private UI_SkillTree skillTree; // skill tree root manage all the points
    private UI ui; // parent script sharing tool tip methods

    // start called after awake
    // thus ensuring skillData is initialized in skillManager's awake before using it here
    private void Start()
    {        
        if(isUnlocked == false)
            UpdateIconColor(GetColorByHex(lockedColorHex)); // default skill icons are locked 
        // UpdateIconColor(skillLockedColor); // default skill icons are locked 
        UnlockDefaultSkill();
    }

    public void UnlockDefaultSkill()
    {
        GetNeededComponents(); // get data ready

        if (skillData.unlockedByDefault) Unlock(); // if set to unlock in unity ui, unlock this tree node
    }

    // init all related components 
    private void GetNeededComponents()
    {
        ui = GetComponentInParent<UI>(); // fetching tool tips methods in UI_ToolTip
        rect = GetComponent<RectTransform>(); // get the tree node location
        skillTree = GetComponentInParent<UI_SkillTree>(true); // get skill tree ui ignoring if it is active
        connectHandler = GetComponent<UI_TreeConnectHandler>();
    }


    // reset the color when component is disabled
    // preventing color issue when disable skill tree and cursor still hovering on tree node
    private void OnDisable()
    {
        if (isLocked)
            UpdateIconColor(GetColorByHex(lockedColorHex)); // reset to locked color if current state is lock
        if (isUnlocked)
            UpdateIconColor(Color.white); // reset to unlocked color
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
        else if (isLocked)
            ui.skillToolTip.LockedSkillEffect(); //coroutine blinking text if current node can't be unlocked
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // ui.skillToolTip.ShowToolTip(true, rect, this); // show tool tip at current rect location
        ui.skillToolTip.ShowToolTip(true, rect, skillData, this); // show tool tip at current rect location
        if (isUnlocked || isLocked) return;
        // only highlight if icon is neither locked nor unlocked,
        // since unlock function use UpdateIconColor that use the last highlight (gray) color
        ToggleNodeHighlight(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(false, rect); // remove tool tip at current rect location
        ui.skillToolTip.StopLockedSkillEffect(); // disable unintended text on skill tree
        if (isUnlocked || isLocked) return;
        // only highlight if icon is neither locked nor unlocked,
        // adding isLocked status since it is not necessary for highlighting one that is already in bright color
        ToggleNodeHighlight(false);
    }

    // toggle highlight color when cursor hover
    private void ToggleNodeHighlight(bool highlight)
    {
        var highlightColor = Color.white * .9f;
        highlightColor.a = 1; // no transparency 
        var colorToApply = highlight ? highlightColor : lastColor;

        UpdateIconColor(colorToApply); // set color to highlight color
    }

    private void Unlock()
    {
        if (isUnlocked)
        {
            Debug.Log("Skill is already unlocked!");
            return;
        }

        isUnlocked = true;
        UpdateIconColor(Color.white); // bright background indicating unlock
        LockConflictNodes(); // lock nodes that is conflict with this

        skillTree.RemoveSkillPoints(skillData.cost); // cost of skill points
        connectHandler
            .UnlockConnectionImage(
                true); // change connection line color

        // chain of changing upgrade type all the way down the skill management hierarchy 
        // skill tree is ui component, while skillManager from player 
        // skillTree.skillManager.GetSkillByType(skillData.skillType).SetSkillUpgrade(skillData.upgradeData);
        skillTree.skillManager.GetSkillByType(skillData.skillType)
            .SetSkillUpgrade(skillData); // passed skillData for skill slot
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

    // lock all child nodes of conflicting node
    private void LockConflictNodes()
    {
        foreach (var node in conflictNodes)
        {
            node.isLocked = true;
            node.LockChildNodes(); // DFS to brute force all child node
        }
    }

    // helper recursive function to traverse all nodes and lock them
    public void LockChildNodes()
    {
        isLocked = true;
        foreach (var node in connectHandler.GetChildNodes()) node.LockChildNodes();
    }

    // reset node color and add back skillpoints
    public void Refound()
    {
        // refund points only if the item is locked 
        // used for consumable item reset points 
        if (isUnlocked == false || skillData.unlockedByDefault)
            return;
        // reset node as unvisited 
        isUnlocked = false;
        isLocked = false;
        UpdateIconColor(GetColorByHex(lockedColorHex)); // reset color
        skillTree.AddSkillPoints(skillData.cost); // add back skill point
        connectHandler.UnlockConnectionImage(false); // set back connection line color
    }
}