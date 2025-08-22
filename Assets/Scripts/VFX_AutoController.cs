using UnityEngine;

public class VFX_AutoController : MonoBehaviour
{
    [SerializeField] private bool autoDestroy = true;

    [SerializeField] private float destroyAfter = 1;

    [Space] [SerializeField] private bool randomOffset = true; // generate hit vfx at random location

    [SerializeField] private bool randomRotation = true; // generate hit vfx at random rotation

    [Header("Random Position")] [SerializeField]
    private float xMinOffset = -0.3f;

    [SerializeField] private float xMaxOffset = 0.3f;
    [SerializeField] private float yMinOffset = -0.3f;
    [SerializeField] private float yMaxOffset = 0.3f;

    [Header("Random Rotation")] [SerializeField]
    private float minRotation;

    [SerializeField] private float maxRotation = 360;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        ApplyRandomOffset(); // spawn at random location around the center
        ApplyRandomRotation(); // spawn location rotate around z 
        if (autoDestroy) Destroy(gameObject, destroyAfter); // destroy the prefab instance after destroyAfter time
    }

    // adjust vfx instance spawn at random location
    private void ApplyRandomOffset()
    {
        if (randomOffset == false) return;
        var xOffset = Random.Range(xMinOffset, xMaxOffset);
        var yOffset = Random.Range(yMinOffset, yMaxOffset);

        transform.position += new Vector3(xOffset, yOffset); // change spawn location 
    }

    // adjust vfx instance spawn at random rotation
    private void ApplyRandomRotation()
    {
        if (randomRotation == false) return;
        var zRotation = Random.Range(minRotation, maxRotation);
        transform.Rotate(0, 0, zRotation); // change spawn rotation 
    }
}