using UnityEngine;
using UnityEngine.UI;

public class UI_TreeConnection : MonoBehaviour
{
    [SerializeField] private RectTransform rotationPoint; // used to set rotation 
    [SerializeField] private RectTransform connectionLength; // used to set length
    [SerializeField] private RectTransform childNodeConnectionPoint; // child node location

    public void DirectConnection(NodeDirectionType direction, float length, float offset)
    {
        var shouldBeActive = direction != NodeDirectionType.None;
        var finalLength = shouldBeActive ? length : 0; // safety check if type is of none, return 0 length 
        var angle = GetDirectionAngle(direction); // get the angle degrees 

        rotationPoint.localRotation =
            Quaternion.Euler(0, 0, angle + offset); // set rotation, offset for flex rotation other than fix angle
        connectionLength.sizeDelta = new Vector2(finalLength, connectionLength.sizeDelta.y); // set length
    }

    // get the ui connection line component  
    public Image GetConnectionImage()
    {
        return connectionLength.GetComponent<Image>();
    }

    // convert direction type to degree
    private float GetDirectionAngle(NodeDirectionType type)
    {
        switch (type)
        {
            case NodeDirectionType.UpLeft: return 135f;
            case NodeDirectionType.Up: return 90f;
            case NodeDirectionType.UpRight: return 45f;
            case NodeDirectionType.Left: return 180f;
            case NodeDirectionType.Right: return 0f;
            case NodeDirectionType.DownLeft: return -135f;
            case NodeDirectionType.Down: return -90f;
            case NodeDirectionType.DownRight: return -45f;
            default: return 0f; // all the undefined directions
        }
    }

    // convert child's world position to parent's local position.
    // position relative to parent
    public Vector2 GetConnectionPoint(RectTransform rect)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle
        (
            rect.parent as RectTransform,
            childNodeConnectionPoint.position,
            null, // camera info
            out var localPosition
        );

        return localPosition;
    }
}

// encapsulate all the connect directions
public enum NodeDirectionType
{
    None,
    UpLeft,
    Up,
    UpRight,
    Left,
    Right,
    DownLeft,
    Down,
    DownRight
}