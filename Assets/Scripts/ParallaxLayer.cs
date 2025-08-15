using System;
using UnityEngine;

[Serializable]
public class ParallaxLayer
{
    [SerializeField] private Transform background;
    [SerializeField] private float parallaxMultiplier; // slugging effect of background movement
    [SerializeField] private float imageWidthOffset = 10f; // ensure image wrapped around to cover all camera width

    // to make endless background 
    private float imageFullWidth;
    private float imageHalfWidth;

    public void Move(float distanceToMove)
    {
        // calculate the new background position 
        background.position = background.position + new Vector3(distanceToMove * parallaxMultiplier, 0f, 0f);
    }

    // get the background image width
    public void CalculateImageWidth()
    {
        imageFullWidth = background.GetComponent<SpriteRenderer>().bounds.size.x; // image full width
        imageHalfWidth = imageFullWidth / 2;
    }

    // shift image background
    public void LoopBackground(float cameraLeftEdge, float cameraRightEdge)
    {
        // get the image edge
        var imageRightEdge = background.position.x + imageHalfWidth - imageWidthOffset;
        var imageLeftEdge = background.position.x - imageHalfWidth + imageWidthOffset;

        // check if camera moves out of the bound of image
        if (cameraLeftEdge > imageRightEdge)
            background.position += Vector3.right * imageFullWidth;
        else if (cameraRightEdge < imageLeftEdge) background.position += Vector3.left * -imageFullWidth;
    }
}