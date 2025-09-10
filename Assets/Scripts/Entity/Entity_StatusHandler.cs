using System.Collections;
using UnityEngine;

// class used to displaying different elemental effects
public class Entity_StatusHandler : MonoBehaviour
{
    [Header("Electrify effect details")] [SerializeField]
    private GameObject lightningStrikeVfx;

    [SerializeField] private float currentCharge;
    [SerializeField] private float maximumCharge = 1f;
    private ElementType currentEffect = ElementType.None;
    private Coroutine electrifyCo; // displaying electrify coroutine 


    // entity properties 
    private Entity entity;
    private Entity_Health entityHealth;
    private Entity_Stats entityStats; // entity stats for resistance
    private Entity_VFX entityVfx;

    public void Awake()
    {
        entity = GetComponent<Entity>(); // get the entity component and all its info 
        entityVfx = GetComponent<Entity_VFX>(); // get the vfx to display element effects
        entityStats = GetComponent<Entity_Stats>(); // stats for resistance 
        entityHealth = GetComponent<Entity_Health>();
    }
    
    // method used by wisp heal to reset all elemental effects 
    public void RemoveAllNegativeEffects()
    {
        StopAllCoroutines();
        currentEffect = ElementType.None; // reset effect to none
        entityVfx.StopAllVfx();
    }

    // special effects based on attack type
    public void ApplyStatusEffect(ElementType element, ElementalEffectData effectData)
    {
        if (element == ElementType.Ice && CanBeApplied(ElementType.Ice))
            ApplyChilledEffect(effectData.chillDuration, effectData.chillSlowMultiplier);
        if (element == ElementType.Fire && CanBeApplied(ElementType.Fire))
            ApplyBurnEffect(effectData.burnDuration, effectData.burnDamage);
        if (element == ElementType.Lightning && CanBeApplied(ElementType.Lightning))
            ApplyElectrifyEffect(effectData.shockDuration, effectData.shockDamage, effectData.shockCharge);
    }

    public bool CanBeApplied(ElementType element)
    {
        if (element == ElementType.Lightning && currentEffect == ElementType.Lightning)
            return true;
        return currentEffect == ElementType.None;
    }

    /*
     * Section of effect coroutine invoked by class outside
     */
    // apply chill coroutine effect
    // reducing player moving speed by multiplying speed with a constant multiplier 
    public void ApplyChilledEffect(float duration, float slowMultiplier)
    {
        // apply resistance reduce speed reduction
        var iceResistance = entityStats.GetElementalResistance(ElementType.Ice);
        var finalDuration = duration * (1 - iceResistance); // resistance applied to duration 

        StartCoroutine(ChilledEffectCo(finalDuration,
            slowMultiplier)); // apply chill vfx effect (no stop coroutine here)
    }

    // apply burn coroutine effect 
    // reducing health overtime
    public void ApplyBurnEffect(float duration, float fireDamage)
    {
        // apply resistance reduce fire damge
        var fireResistance = entityStats.GetElementalResistance(ElementType.Fire);
        var finalDamage = fireDamage * (1 - fireResistance); // resistance applied to duration 

        StartCoroutine(BurnEffectCo(duration,
            finalDamage)); // apply chill vfx effect (no stop coroutine here)
    }

    /*
     * Section of coroutine implementing the elemental effects
     */
    // implementation of chill effect
    private IEnumerator ChilledEffectCo(float duration, float slowMultiplier)
    {
        entity.SlowDownEntity(duration, slowMultiplier); // slow down player
        currentEffect = ElementType.Ice;
        entityVfx.PlayOnStatusVfx(duration, ElementType.Ice); // start vfx

        yield return new WaitForSeconds(duration);
        currentEffect = ElementType.None; // stop vfx
    }

    // implementation of burning effect 
    private IEnumerator BurnEffectCo(float duration, float totalDamage)
    {
        currentEffect = ElementType.Fire;
        entityVfx.PlayOnStatusVfx(duration, ElementType.Fire);

        const int ticksPerSecond = 2;
        var tickCount = Mathf.RoundToInt(ticksPerSecond * duration);
        var tickInterval = 1f / ticksPerSecond; // damage total duration in float

        var damagePerTick = totalDamage / tickCount;

        for (var i = 0; i < tickCount; i++)
        {
            entityHealth.ReduceHealth(damagePerTick);
            yield return new WaitForSeconds(tickInterval); // simulate of delaying damage
        }

        currentEffect = ElementType.None; // restore element status 
    }

    // end of electrify status
    private void StopElectrifyEffect()
    {
        currentEffect = ElementType.None;
        currentCharge = 0;
        entityVfx.StopAllVfx();
    }

    // doing electrify damage 
    private void DoLightningStrike(float damage)
    {
        Instantiate(lightningStrikeVfx, transform.position, Quaternion.identity);
        entityHealth.ReduceHealth(damage);
    }

    private IEnumerator ElectrifyEffectCo(float duration)
    {
        currentEffect = ElementType.Lightning;
        entityVfx.PlayOnStatusVfx(duration, ElementType.Lightning);

        yield return new WaitForSeconds(duration); // displaying electrify status for a period of time
        StopElectrifyEffect();
    }

    public void ApplyElectrifyEffect(float duration, float damage, float charge)
    {
        // electrify resistance
        var lightningResistance = entityStats.GetElementalResistance(ElementType.Lightning);
        var finalCharge = charge * (1 - lightningResistance); // make it harder to build up the electricity charge
        currentCharge += finalCharge; // increase electrify counter

        if (currentCharge >= maximumCharge)
        {
            // do electrify damage if reaching threshold
            DoLightningStrike(charge);
            StopElectrifyEffect(); // exit electrify vfx status   
            return;
        }

        if (electrifyCo != null) // prevent multiple undefined damage count 
            StopCoroutine(electrifyCo);
        electrifyCo = StartCoroutine(ElectrifyEffectCo(duration));
        // StartCoroutine(ElectrifyEffectCo(duration));
    }
}