using System.Collections;
using UnityEngine;

public class Player_VFX : Entity_VFX
{
    [Header("Image Echo VFX")] [Range(0.01f, 0.2f)] [SerializeField]
    private float imageEchoInterval = 0.5f;

    [SerializeField] private GameObject imageEchoPrefab;
    private Coroutine imageEchoCo;

    // used for ice blast vfx effect
    public void CreateEffectOf(GameObject effect, Transform target)
    {
        Instantiate(effect, target.position, Quaternion.identity);
    }

    private IEnumerator imageEchoEffectCo(float duration)
    {
        float timeTracker = 0;

        while (timeTracker < duration)
        {
            CreateImageEcho(); // shadow fading effect
            yield return new WaitForSeconds(imageEchoInterval); // wait sometime for next shadow effect
            timeTracker += imageEchoInterval;
        }
    }

    // method creating shadow effect by instantiating the prefab object VFX_ImageEcho
    private void CreateImageEcho()
    {
        var imageEcho = Instantiate(imageEchoPrefab, transform.position, transform.rotation); // create prefab instance
        imageEcho.GetComponentInChildren<SpriteRenderer>().sprite =
            sr.sprite; // assign new sprite render to the prefab instance
    }

    // method to trigger the coroutine 
    public void DoImageEchoEffect(float duration)
    {
        if (imageEchoCo != null) StopCoroutine(imageEchoCo);
        imageEchoCo = StartCoroutine(imageEchoEffectCo(duration));
    }
}