using System.Collections;
using UnityEngine;

public class Entity_StatusHandler : MonoBehaviour
{
    private ElementType currentEffect = ElementType.None;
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

    public bool CanBeApplied(ElementType element)
    {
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

    // implementation of burn effect 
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
            entityHealth.ReduceHp(damagePerTick);
            yield return new WaitForSeconds(tickInterval); // simulate of delaying damage
        }

        currentEffect = ElementType.None; // restore element status 
    }
}