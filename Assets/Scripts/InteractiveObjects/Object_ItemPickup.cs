using UnityEngine;

public class Object_ItemPickup : MonoBehaviour
{
    private SpriteRenderer sr;

    [SerializeField] private Item_DataSO itemData;

    // OnValidate is an editor-time helper method that keeps the GameObject state in sync with Inspector values.
    // It runs whenever any Inspector value changes in Editor mode (before Play mode).
    // Editor mode and Play mode are two operational modes inside the same Unity process.
    // Editor mode runs continuously while Unity is open, whereas Play mode runs only when the game is playing.
    // Item_DataSO (ScriptableObject) acts as a centralized data manager for items.
    // When it is assigned to the itemData field in Unity, all relevant values of the GameObject
    // using this script are automatically updated by the Item_DataSO via OnValidate.           
    private void OnValidate()
    {
        if (itemData == null)
            return;

        sr = GetComponent<SpriteRenderer>();
        sr.sprite = itemData.itemIcon;
        gameObject.name = "Object_ItemPickup - " + itemData.itemName;
    }

    // what to do when player collide with this item
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Player picked up item - " + itemData.itemName);
        Destroy(gameObject);
    }
}