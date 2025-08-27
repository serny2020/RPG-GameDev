using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_TreeNode : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [SerializeField] private Skill_DataSO skillData; // scriptable object, object data is attached in unity ui
    [SerializeField] private string skillName; // for development in unity UI
    [SerializeField] private Image skillIcon; // for visual feedback 

    // [SerializeField] private Color skillLockedColor; // color for locked skill. Now use the hex code below instead 
    [SerializeField] private string lockedColorHex = "#9F9797";

    // variable to show if skill is lock
    public bool isUnlocked;
    public bool isLocked;
    private Color lastColor; // color before hovering 
    private RectTransform rect; // get the current tree node location
    private UI ui; // parent script sharing tool tip methods

    private void Awake()
    {
        ui = GetComponentInParent<UI>(); // fetching tool tips methods in UI_ToolTip
        rect = GetComponent<RectTransform>(); // get the tree node location

        UpdateIconColor(GetColorByHex(lockedColorHex)); // default skill icons are locked 
        // UpdateIconColor(skillLockedColor); // default skill icons are locked 
    }

    // update the member variable from scriptable object
    private void OnValidate()
    {
        if (skillData == null) return;
        skillName = skillData.displayName;
        skillIcon.sprite = skillData.icon;
        gameObject.name = "UI_TreeNode_" + skillData.displayName;
    }


    public void OnPointerDown(PointerEventData eventData)
    {
        if (CanBeUnlocked()) Unlock();
        else Debug.Log("Can't unlock");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(true, rect, skillData); // show tool tip at current rect location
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
    }


    // each skill node can be visited only once
    private bool CanBeUnlocked()
    {
        if (isLocked || isUnlocked) return false;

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
}