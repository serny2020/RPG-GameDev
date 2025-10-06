using UnityEngine;

public class UI_ToolTip : MonoBehaviour
{
    [SerializeField] private Vector2 offset = new(300, 20); // distance 300 offset on x, 20 on y
    private RectTransform rectTransform; // get the target icon location

    protected virtual void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    // display tool tip if show bool is set to false at the current target icon location
    public virtual void ShowToolTip(bool show, RectTransform targetRect)
    {
        if (show == false)
        {
            rectTransform.position = new Vector2(9999, 9999); // move the tool tip to a far distance
            return;
        }

        UpdatePosition(targetRect); // show tool tip
    }

    // show the tool icon at current target icon position
    // adjustment is implemented to fit inside screen
    private void UpdatePosition(RectTransform targetRect)
    {
        rectTransform.position = targetRect.position; // tree node position 
        var screenTop = Screen.height;
        var screenBottom = 0;

        // adjusting horizontal position 
        var screenCenterX = Screen.width / 2;
        Vector2 targetPosition = targetRect.position;

        // reset position on x to new coordinate that is x offset to the tree node
        // appear of opposite side depending on location relative to screen center
        targetPosition.x = targetPosition.x > screenCenterX ? targetPosition.x - offset.x : targetPosition.x + offset.x;

        // adjusting vertical position
        var verticalHalf = rectTransform.sizeDelta.y / 2f; // get the half of screen
        var topY = targetPosition.y + verticalHalf; // top of tool tip
        var bottomY = targetPosition.y - verticalHalf;
        if (topY > screenTop)
            // if tool tip y appear out of screen
            // reset tool tip y location to position offset to top of screen 
            targetPosition.y = screenTop - verticalHalf - offset.y;
        else if (bottomY < screenBottom)
            targetPosition.y = screenBottom + verticalHalf + offset.y;
        rectTransform.position = targetPosition;
    }

    // return the formated text
    // used in subclasses, such as skillToolTip
    protected string GetColoredText(string color, string text)
    {
        return $"<color={color}>{text}</color>";
    }
}