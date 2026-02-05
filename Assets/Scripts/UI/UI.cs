using UnityEngine;

// attached to parent of all UIs for sharing tool tip info and tree node location
public class UI : MonoBehaviour
{
    [SerializeField]
    private GameObject[] uiElements; // collection of all ui elements that can be closed with keyboard esc

    public bool alternativeInput { get; private set; }
    private PlayerInputSet input; // from player script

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

    // UI components
    public UI_Options optionsUI { get; private set; }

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
        optionsUI = GetComponentInChildren<UI_Options>(true); // for ui display
    }

    // init skill slot ui
    private void Start()
    {
        skillTreeUI.UnlockDefaultSkills();
    }

    // diable control while ui is open
    private void StopPlayerControls(bool stopControls)
    {
        if (stopControls)
            input.Player.Disable();
        else
            input.Player.Enable();
    }

    // disable game control when option ui is open
    private void StopPlayerControlsIfNeeded()
    {
        foreach (var element in uiElements)
            if (element.activeSelf)
            {
                StopPlayerControls(true);
                return;
            }

        StopPlayerControls(false);
    }

    // keyboard control on ui
    public void SetupControlsUI(PlayerInputSet inputSet)
    {
        input = inputSet;

        input.UI.SkillTreeUI.performed += ctx => ToggleSkillTreeUI();
        input.UI.InventoryUI.performed += ctx => ToggleInventoryUI();

        input.UI.AlternativeInput.performed += ctx => alternativeInput = true;
        input.UI.AlternativeInput.canceled += ctx => alternativeInput = false;

        input.UI.OptionsUI.performed += ctx =>
        {
            // check if current ui element is active, close it if true
            foreach (var element in uiElements)
                if (element.activeSelf)
                {
                    Time.timeScale = 1; // resume time of game
                    SwitchToInGameUI();
                    return;
                }

            Time.timeScale = 0; // stop the time of game when option ui is open
            OpenOptionsUI();
        };
    }

    // display options UI
    public void OpenOptionsUI()
    {
        // close other ui components 
        foreach (var element in uiElements)
            element.gameObject.SetActive(false);

        HideAllTooltips();
        StopPlayerControls(true); // disable player control
        optionsUI.gameObject.SetActive(true);
    }

    // close options UI
    public void SwitchToInGameUI()
    {
        foreach (var element in uiElements)
            element.gameObject.SetActive(false);

        HideAllTooltips();
        StopPlayerControls(false);
        inGameUI.gameObject.SetActive(true);

        // address ui components overlapping
        skillTreeEnabled = false;
        inventoryEnabled = false;
    }

    public void ToggleSkillTreeUI()
    {
        skillTreeUI.transform.SetAsLastSibling();
        SetTooltipsAsLastSibling();

        // toggle skill tree
        skillTreeEnabled = !skillTreeEnabled;
        skillTreeUI.gameObject.SetActive(skillTreeEnabled);
        // disable tool tip, when skill tree is toggle off and mouse is still stay on the tool tip
        // skillToolTip.ShowToolTip(false, null);
        HideAllTooltips();

        // StopPlayerControls(skillTreeEnabled);
        StopPlayerControlsIfNeeded();
    }

    public void ToggleInventoryUI()
    {
        inventoryUI.transform.SetAsLastSibling(); // move to the top of ui layers
        SetTooltipsAsLastSibling(); // las sibling is top of others on display

        inventoryEnabled = !inventoryEnabled;
        inventoryUI.gameObject.SetActive(inventoryEnabled);
        HideAllTooltips();
        // statToolTip.ShowToolTip(false, null);
        // itemToolTip.ShowToolTip(false, null);

        // StopPlayerControls(inventoryEnabled);
        StopPlayerControlsIfNeeded();
    }

    public void OpenStorageUI(bool openStorageUI)
    {
        storageUI.gameObject.SetActive(openStorageUI);
        StopPlayerControls(openStorageUI);

        if (openStorageUI == false)
        {
            craftUI.gameObject.SetActive(false);
            HideAllTooltips();
        }
    }

    public void OpenMerchantUI(bool openMerchantUI)
    {
        merchantUI.gameObject.SetActive(openMerchantUI);
        StopPlayerControls(openMerchantUI);

        if (openMerchantUI == false)
            HideAllTooltips();
    }

    // method to turn off all tooltips when player exit collider of blacksmith
    public void HideAllTooltips()
    {
        itemToolTip.ShowToolTip(false, null);
        skillToolTip.ShowToolTip(false, null);
        statToolTip.ShowToolTip(false, null);
    }

    // ensure tool tips stay on top of other ui elements 
    private void SetTooltipsAsLastSibling()
    {
        itemToolTip.transform.SetAsLastSibling();
        skillToolTip.transform.SetAsLastSibling();
        statToolTip.transform.SetAsLastSibling();
    }
}