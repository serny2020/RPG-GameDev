using UnityEngine;

// attached to parent of all UIs for sharing tool tip info and tree node location
public class UI : MonoBehaviour
{
    #region UI Components

    public UI_SkillToolTip skillToolTip { get; private set; }
    public UI_ItemToolTip itemToolTip { get; private set; }

    // variable used to toggle skill tree
    public UI_SkillTree skillTreeUI { get; private set; }
    public UI_Inventory inventoryUI { get; private set; }

    // used to display stat tooltip
    public UI_StatToolTip statToolTip { get; private set; }

    // for updating storage ui 
    public UI_Storage storageUI { get; private set; }

    // for ui craft
    public UI_Craft craftUI { get; private set; }

    // merchant list
    public UI_Merchant merchantUI { get; private set; }

    // skill slot
    public UI_InGame inGameUI { get; private set; }

    #endregion

    private bool skillTreeEnabled;
    private bool inventoryEnabled;

    private void Awake()
    {
        itemToolTip = GetComponentInChildren<UI_ItemToolTip>(); // for displaying item tool tip
        skillToolTip =
            GetComponentInChildren<UI_SkillToolTip>(); // used in tree node for calling corresponding location related methods
        skillTreeUI = GetComponentInChildren<UI_SkillTree>(true); // getComponent works even skill tree is disabled 
        statToolTip = GetComponentInChildren<UI_StatToolTip>();

        inventoryUI = GetComponentInChildren<UI_Inventory>(true); // for player equip and inventory 
        storageUI = GetComponentInChildren<UI_Storage>(true);
        craftUI = GetComponentInChildren<UI_Craft>(true); // for craft ui 
        merchantUI = GetComponentInChildren<UI_Merchant>(true); // for merchant
        inGameUI = GetComponentInChildren<UI_InGame>(true);

        skillTreeEnabled =
            skillTreeUI.gameObject
                .activeSelf; // store condition of whether ui is enabled/disabled in the scene when starts,
        // avoiding double click to disable if ui is enabled already

        inventoryEnabled = inventoryUI.gameObject.activeSelf;
    }

    // init skill slot ui
    private void Start()
    {
        skillTreeUI.UnlockDefaultSkills();
    }

    // method to turn off all tooltips when player exit collider of blacksmith
    public void SwitchOffAllTooltips()
    {
        itemToolTip.ShowToolTip(false, null);
        skillToolTip.ShowToolTip(false, null);
        statToolTip.ShowToolTip(false, null);
    }

    public void ToggleSkillTreeUI()
    {
        // toggle skill tree
        skillTreeEnabled = !skillTreeEnabled;
        skillTreeUI.gameObject.SetActive(skillTreeEnabled);
        // disable tool tip, when skill tree is toggle off and mouse is still stay on the tool tip
        skillToolTip.ShowToolTip(false, null);
    }

    public void ToggleInventoryUI()
    {
        inventoryEnabled = !inventoryEnabled;
        inventoryUI.gameObject.SetActive(inventoryEnabled);
        statToolTip.ShowToolTip(false, null);
        itemToolTip.ShowToolTip(false, null);
    }
}