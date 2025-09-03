using System.Collections;
using UnityEngine;

public class Entity_VFX : MonoBehaviour
{
    [Header("On Damage VFX")] [SerializeField]
    private Material onDamageMaterial; // get the damage material

    [SerializeField] private float onDamageVfxDuration = .2f;

    [Header("On Doing Damage VFX")] [SerializeField]
    private GameObject hitVfx; // get the reference to hit vfx prefab

    [SerializeField] private GameObject critHitVfx;

    [SerializeField] private Color hitVfxColor = Color.white; // settings of vfx hit color, default white

    [Header("Element Colors")] [SerializeField]
    private Color chillVfx = Color.cyan; // display ice attack vfx 

    [SerializeField] private Color burnVfx = Color.red; // default burn effect color
    [SerializeField] private Color electrifyVfx = Color.yellow; // default electrify effect color

    private Entity entity; // get the entity information 

    private Coroutine onDamageVfxCoroutine; // coroutine variable 

    private Color originalHitVfxColor;
    private Material originalMaterial;

    protected SpriteRenderer sr; // get the animator

    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.material;
        entity = GetComponent<Entity>();
        originalHitVfxColor = hitVfxColor; // vfx color of normal attack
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

    // display different vfx effect based on whether is critical damage or element type
    public void CreateOnHitVFX(Transform target, bool isCrit, ElementType element)
    {
        var hitPrefab = isCrit ? critHitVfx : hitVfx; // display different animation depend on whether is crit hit
        // instantiate prefab objects from the reference
        var vfx = Instantiate(hitPrefab, target.position, Quaternion.identity);
        // vfx.GetComponentInChildren<SpriteRenderer>().color = hitVfxColor; // assign the color to vfx instance 
        // commented out below so hit vfx effect remain white
        // vfx.GetComponentInChildren<SpriteRenderer>().color = GetElementColor(element); // assign the color to vfx instance, color depend on element type

        if (entity.facingDirection == -1 && isCrit)
            // flip direction of animation if cirtical attack from opposite 
            vfx.transform.Rotate(0, 180, 0);
    }

    // change the vfx color according to attack type of element 
    // public void UpdateOnHitColor(ElementType element)
    // {
    //     if (element == ElementType.Ice) hitVfxColor = chillVfx;
    //     if (element == ElementType.None) hitVfxColor = originalHitVfxColor;
    // }

    // method to display different vfx color based on element type
    public Color GetElementColor(ElementType element)
    {
        switch (element)
        {
            case ElementType.Ice:
                return chillVfx;
            case ElementType.Fire:
                return burnVfx;
            case ElementType.Lightning:
                return electrifyVfx;
            default:
                return Color.white;
        }
    }


    // vfx effect on entity in chill attack
    public void PlayOnStatusVfx(float duration, ElementType element)
    {
        if (element == ElementType.Ice) StartCoroutine(PlayStatusVfxCo(duration, chillVfx));
        if (element == ElementType.Fire) StartCoroutine(PlayStatusVfxCo(duration, burnVfx));
        if (element == ElementType.Lightning) StartCoroutine(PlayStatusVfxCo(duration, electrifyVfx));
    }

    // implementation of coroutine for elemental vfx
    private IEnumerator PlayStatusVfxCo(float duration, Color effectColor)
    {
        var tickInterval = .25f; // how long the color toggles last
        float timeHasPassed = 0;

        // brighter and darker versions of the given color
        var lightColor = effectColor * 1.2f;
        var darkColor = effectColor * .9f;

        var toggle = false;

        // Loop until time runs out
        while (timeHasPassed < duration)
        {
            sr.color = toggle ? lightColor : darkColor; // alternate color
            toggle = !toggle; // flip boolean

            yield return new WaitForSeconds(tickInterval);
            timeHasPassed += tickInterval;
        }

        // reset sprite color
        sr.color = Color.white;
    }

    // stop all vfx
    public void StopAllVfx()
    {
        StopAllCoroutines();
        sr.color = Color.white;
        sr.material = originalMaterial;
    }
}