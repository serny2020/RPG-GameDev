using System;
using UnityEngine;

[Serializable]
public class UI_TreeConnectionDetails
{
    public NodeDirectionType direction; // get the direction, definition of type is enum from UI_TreeConnection
    [Range(100f, 350f)] public float length; // length of connection
    public UI_TreeConnectHandler childNode; // child node location
}

public class UI_TreeConnectHandler : MonoBehaviour
{
    [SerializeField] private UI_TreeConnection[] connections; // all the connection lines

    [SerializeField]
    private UI_TreeConnectionDetails[] connectionDetails; // connection properties, 1-to-1 mapping to connections list

    private RectTransform rect => GetComponent<RectTransform>();

    private void OnValidate()
    {
        if (connectionDetails.Length <= 0) return; // simple return if no connection details is created in unity ui
        // if (rect == null) rect = GetComponent<RectTransform>(); // this has null pointer error
        if (connectionDetails.Length != connections.Length)
            Debug.Log("Amount of details should be same as amount of connections. - " + gameObject.name);
        UpdateConnections(); // update value when there is a change 
    }

    // method set the values from details for each connection
    private void UpdateConnections()
    {
        for (var i = 0; i < connectionDetails.Length; i++)
        {
            var detail = connectionDetails[i];
            var connection = connections[i];
            connection.DirectConnection(detail.direction, detail.length); // passing the value from details

            var targetPos =
                connection.GetConnectionPoint(
                    rect); // get the new position relative to parent (parent's local position)
            detail.childNode.SetPosition(targetPos); // set the child node position to new position
        }
    }

    // set the position of current node to new position
    // anchoredPosition means position relative to parent node
    public void SetPosition(Vector2 position)
    {
        rect.anchoredPosition = position;
    }
}