using System.Collections;
using UnityEngine;

public class Entity_VFX : MonoBehaviour
{
    [Header("On Damage VFX")] [SerializeField]
    private Material onDamageMaterial; // get the damage material

    [SerializeField] private float onDamageVfxDuration = .2f;

    [Header("On Doing Damage VFX")] [SerializeField]
    private GameObject hitVfx; // get the reference to hit vfx prefab

    [SerializeField] private Color hitVfxColor = Color.white; // settings of vfx hit color, default white

    private Coroutine onDamageVfxCoroutine; // coroutine variable 
    private Material originalMaterial;

    private SpriteRenderer sr; // get the animator

    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.material;
    }

    public void PlayOnDamageVfx()
    {
        if (onDamageVfxCoroutine != null) StopCoroutine(onDamageVfxCoroutine); // only allow coroutine happen once
        onDamageVfxCoroutine = StartCoroutine(onDamageVfxCo());
    }

    private IEnumerator onDamageVfxCo()
    {
        // starts coroutine that play the damage 
        sr.material = onDamageMaterial;
        yield return new WaitForSeconds(onDamageVfxDuration);
        sr.material = originalMaterial;
    }

    public void CreateOnHitVFX(Transform target)
    {
        // instantiate prefab objects from the reference
        var vfx = Instantiate(hitVfx, target.position, Quaternion.identity);
        vfx.GetComponentInChildren<SpriteRenderer>().color = hitVfxColor; // assign the color to vfx instance 
    }
}