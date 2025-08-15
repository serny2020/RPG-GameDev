using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] private ParallaxLayer[] backgrounds; // section for endless background

    // get the camera
    private Camera cam;
    private float cameraHalfWidth; // get the camera width for endless background
    private float lastCameraPositionX; // store the last position to get the camera moving distance


    private void Awake()
    {
        cam = Camera.main;
        cameraHalfWidth = cam.orthographicSize * cam.aspect;
        // initialize the image width
        CalcualateImageWidth();
    }

    private void FixedUpdate()
    {
        // calculate the moving distance within a frame
        var currentCameraPositionX = cam.transform.position.x;
        var distanceToMove = currentCameraPositionX - lastCameraPositionX;
        lastCameraPositionX = currentCameraPositionX;
        // get the camera edge of the current frame
        var cameraLeftEdge = currentCameraPositionX - cameraHalfWidth;
        var cameraRightEdge = currentCameraPositionX + cameraHalfWidth;

        // move each background 
        foreach (var background in backgrounds)
        {
            background.Move(distanceToMove);
            // moving the background ahead of the camera
            background.LoopBackground(cameraLeftEdge, cameraRightEdge);
        }
    }

    // get the image width
    private void CalcualateImageWidth()
    {
        foreach (var background in backgrounds) background.CalculateImageWidth();
    }
}