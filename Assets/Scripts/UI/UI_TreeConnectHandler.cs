using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// class that encapsulate child nodes and connection 
[Serializable]
public class UI_TreeConnectionDetails
{
    public NodeDirectionType direction; // get the direction, definition of type is enum from UI_TreeConnection
    [Range(100f, 350f)] public float length; // length of connection
    public UI_TreeConnectHandler childNode; // child node location
    [Range(-50f, 50f)] public float rotation; // adding flex rotation of child node
}

public class UI_TreeConnectHandler : MonoBehaviour
{
    [SerializeField] private UI_TreeConnection[] connections; // all the connection lines

    [SerializeField]
    private UI_TreeConnectionDetails[] connectionDetails; // connection properties, 1-to-1 mapping to connections list

    private Image connectionImage; // used to set the color of connection line
    private Color originalColor; // used to store original color of line before connection 

    private RectTransform rect => GetComponent<RectTransform>();

    private void Awake()
    {
        if (connectionImage != null) originalColor = connectionImage.color; // store the original line color
    }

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

            connection.DirectConnection(detail.direction, detail.length,
                detail.rotation); // passing the value from details

            var targetPos =
                connection.GetConnectionPoint(
                    rect); // get the new position relative to parent (parent's local position)
            var connectionImage = connection.GetConnectionImage(); // get the connection line image

            // avoid null pointer if no child node is attached,
            // reference to connection is attached
            if (detail.childNode == null) continue;

            detail.childNode.SetPosition(targetPos); // set the child node position to new position
            detail.childNode
                .SetConnectionImage(connectionImage); // assign connection image from child to current variable 
            detail.childNode.transform.SetAsLastSibling(); // ensure rendering order to avoid icon rendering block 
        }
    }

    // method to update location of child nodes when root node location changes
    public void UpdateAllConnections()
    {
        UpdateConnections();
        // nodes are flatten in list already 
        foreach (var node in connectionDetails)
        {
            if (node.childNode == null) continue;
            node.childNode.UpdateConnections();
        }
    }

    // get connection image from child
    public void SetConnectionImage(Image image)
    {
        connectionImage = image;
    }

    // method to update line color when connected
    public void UnlockConnectionImage(bool unlocked)
    {
        if (connectionImage == null) return;
        connectionImage.color =
            unlocked
                ? Color.white
                : originalColor; //Assign to connectionImage.color either Color.white or originalColor, depending on unlocked.
    }

    // set the position of current node to new position
    // anchoredPosition means position relative to parent node
    public void SetPosition(Vector2 position)
    {
        rect.anchoredPosition = position;
    }

    // store all child node of current node in list
    // used to lock all the children node of the current root automatically 
    public UI_TreeNode[] GetChildNodes()
    {
        var childrenToReturn = new List<UI_TreeNode>();

        // iterate connectionDetails to get tree node component of each child
        foreach (var node in connectionDetails)
            if (node.childNode != null)
                // node is of type UI_TreeConnectionDetail encapsulating child tree nodes and connection properties 
                childrenToReturn.Add(node.childNode.GetComponent<UI_TreeNode>());
        return childrenToReturn.ToArray(); // convert dynamic list to array
    }
}