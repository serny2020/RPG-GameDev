using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] private ParallaxLayer[] backgrounds; // section for endless background
    private float cameraHalfWidth; // get the camera width for endless background
    private float lastCameraPositionX; // store the last position to get the camera moving distance

    // get the camera
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
        cameraHalfWidth = mainCamera.orthographicSize * mainCamera.aspect;
        // initialize the image width
        InitializeLayers();
    }

    private void Start()
    {
        lastCameraPositionX =
            mainCamera.transform.position.x; // match the starting camera X to avoid shift background when game start
    }

    private void FixedUpdate()
    {
        // calculate the moving distance within a frame
        var currentCameraPositionX = mainCamera.transform.position.x;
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
    private void InitializeLayers()
    {
        foreach (var background in backgrounds) background.CalculateImageWidth();
    }
}