using UnityEngine;

// class for update player character ui value 
// depends on ui_StatSlot to set its values
public class UI_PlayerStats : MonoBehaviour
{
    private UI_StatSlot[] uiStatSlots;
    private Inventory_Player inventory;

    private void Awake()
    {
        uiStatSlots = GetComponentsInChildren<UI_StatSlot>();

        inventory = FindFirstObjectByType<Inventory_Player>();
        inventory.OnInventoryChange +=
            UpdateStatsUI; // subscript to listener, update character ui slot if update is triggered
    }

    private void Start()
    {
        UpdateStatsUI(); // update all ui values
    }

    private void UpdateStatsUI()
    {
        foreach (var statSlot in uiStatSlots)
            statSlot.UpdateStatValue(); // for each character ui slots update all values according to the type in player status 
    }
}