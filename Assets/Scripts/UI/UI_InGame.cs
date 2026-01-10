using System.Collections.Generic;
using TMPro;
using Unity.Mathematics.Geometry;
using UnityEngine;
using UnityEngine.UI;

public class UI_InGame : MonoBehaviour
{
    private Player player;

    private Inventory_Player inventory;
    private UI_SkillSlot[] skillSlots;

    [SerializeField] private RectTransform healthRect;
    [SerializeField] private Slider healthSlider;

    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Quick Item Slots")] [SerializeField]
    private float yOffsetQuickItemParent = 150;

    [SerializeField] private Transform quickItemOptionsParent;
    private UI_QuickItemSlotOption[] quickItemOptions;
    private UI_QuickItemSlot[] quickItemSlots;


    private void Start()
    {
        quickItemSlots = GetComponentsInChildren<UI_QuickItemSlot>();

        // NOTE: since start called after awake, get player here avoid reference before player init itself
        player = FindFirstObjectByType<Player>();

        player.health.OnHealthUpdate += UpdateHealthBar; // init health ui 
        // skillSlots = GetComponentsInChildren<UI_SkillSlot>(true);
        //
        inventory = player.inventory;
        // inventory.OnQuickSlotUsed += UpdateQuickSlotsUI; // register and init quick access slot. this implementation
        // is replaced by a quickItem list with for loop to upateQuickSlotUI
        inventory.OnInventoryChange += UpdateQuickSlotsUI;
        // inventory.OnInventoryChange += UpdateQuickSlotsUI;
        inventory.OnQuickSlotUsed += PlayQuickSlotFeedback;
    }

    public void PlayQuickSlotFeedback(int slotNumber) => quickItemSlots[slotNumber].SimulateButtonFeedback();

    // function to be registered in event to set up slots 
    // public void UpdateQuickSlotsUI(int slotNumber, Inventory_Item itemInSlot)
    public void UpdateQuickSlotsUI()
    {
        // quickItemSlots[slotNumber].UpdateQuickSlotUI(itemInSlot);
        Inventory_Item[] quickItems = inventory.quickItems;
        for (int i = 0; i < quickItems.Length; i++)
            quickItemSlots[i].UpdateQuickSlotUI(quickItems[i]);
    }

    // display quick access item options ui
    public void OpenQuickItemOptions(UI_QuickItemSlot quickItemSlot, RectTransform targetRect)
    {
        if (quickItemOptions == null) // activate quick access slot ui
            quickItemOptions = quickItemOptionsParent.GetComponentsInChildren<UI_QuickItemSlotOption>(true);

        // get consumable inventory item from player 
        
        var consumables = inventory.itemList.FindAll(item => item.itemData.itemType == ItemType.Consumable);
        
        // place those in the quick access ui
        for (var i = 0; i < quickItemOptions.Length; i++)
            if (i < consumables.Count)
            {
                // fill up placeholder with consumable from player inventory 
                quickItemOptions[i].gameObject.SetActive(true);
                quickItemOptions[i].SetupOption(quickItemSlot, consumables[i]);
            }
            else
            {
                // hide other placeholder slots 
                quickItemOptions[i].gameObject.SetActive(false);
            }
        // place options ui 
        quickItemOptionsParent.position = targetRect.position + Vector3.up * yOffsetQuickItemParent;
    }
    
    // hide quick access item options ui
    public void HideQuickItemOptions()
    {
        quickItemOptionsParent.position = new Vector3(0, 9999);
    }

    public UI_SkillSlot GetSkillSlot(SkillType skillType)
    {
        if (skillSlots == null)
            // init skill slot place holder
            skillSlots = GetComponentsInChildren<UI_SkillSlot>(true);

        // update skill slot ui based on skill tree node
        foreach (var slot in skillSlots)
            if (slot.skillType == skillType)
            {
                // activate skill slot with corresponding skill
                slot.gameObject.SetActive(true);
                return slot;
            }

        return null;
    }

    private void UpdateHealthBar()
    {
        float currentHealth = Mathf.RoundToInt(player.health.GetCurrentHealth());
        var maxHealth = player.stats.GetMaxHealth();
        var sizeDiffrnece = Mathf.Abs(maxHealth - healthRect.sizeDelta.x);

        if (sizeDiffrnece > .1f)
            healthRect.sizeDelta = new Vector2(maxHealth, healthRect.sizeDelta.y);


        healthText.text = currentHealth + "/" + maxHealth;
        healthSlider.value = player.health.GetHealthPercent();
    }
}