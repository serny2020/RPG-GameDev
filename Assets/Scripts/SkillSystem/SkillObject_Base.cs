using UnityEngine;

public class SkillObject_Base : MonoBehaviour
{
    protected Rigidbody2D rb;
    [SerializeField] private GameObject onHitVfx; // play damage vfx
    protected bool targetGotHit; // used to play damage vfx from throwing sword
    protected Transform lastTarget; // used by shadow entity to generate on the other side of enemy

    [Space] [SerializeField] protected LayerMask whatIsEnemy;
    [SerializeField] protected Transform targetCheck;
    [SerializeField] protected float checkRadius = 1;
    protected DamageScaleData damageScaleData; // damage scale factor 

    protected Entity_Stats playerStats; // holding shards factor of doing damages 
    protected ElementType usedElement; // used to display different vfx based on element type

    protected Animator anim; // used to transit to spin state

    protected virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    protected virtual void OnDrawGizmos()
    {
        if (targetCheck == null) targetCheck = transform; // assign to the current object if not assigned in unity
        // detecting enemy 
        Gizmos.DrawWireSphere(targetCheck.position, checkRadius);
    }

    protected Collider2D[] GetEnemiesAround(Transform t, float radius)
    {
        // detecting enemies within the radius of the current position 
        return Physics2D.OverlapCircleAll(t.position, radius, whatIsEnemy);
    }

    // perform damage within the radius of current position
    protected void DamageEnemiesInRadius(Transform t, float radius)
    {
        // iterate all enemies within listed range of position
        foreach (var target in GetEnemiesAround(t, radius))
        {
            var damageable = target.GetComponent<IDamageable>();
            if (damageable == null) continue; // skip non-damageable object

            // var effectData =
            //     new ElementalEffectData(playerStats,
            //         damageScaleData); // get attack value based on player's attack properties and damage multiplier 
            //
            // var physDamage = playerStats.GetPhysicalDamage(out var isCrit, damageScaleData.physical);
            // var elemDamage = playerStats.GetElementalDamage(out var element, damageScaleData.elemental);
            //
            // // do damage: physical damage, element damage, element type
            // // use current object's location (transform) as attacker 
            // damageable.TakeDamage(physDamage, elemDamage, element, transform);
            //
            // // display element damage effect
            // if (element != ElementType.None)
            //     target.GetComponent<Entity_StatusHandler>().ApplyStatusEffect(element, effectData);
            //
            // usedElement = element; // store the element type for vfx effect color

            var attackData = playerStats.GetAttackData(damageScaleData);
            var statusHandler = target.GetComponent<Entity_StatusHandler>();

            var physDamage = attackData.physicalDamage;
            var elementalDamage = attackData.elementalDamage;
            var element = attackData.element;

            targetGotHit = damageable.TakeDamage(physDamage, elementalDamage, element, transform);
            // display element damage effect
            if (element != ElementType.None)
                statusHandler?.ApplyStatusEffect(element, attackData.effectData);

            // play damage vfx if current skill is attacking target
            if (targetGotHit)
            {
                lastTarget = target.transform; // store the lastTarget, to generate shadow on the other side
                Instantiate(onHitVfx, target.transform.position, Quaternion.identity);
            }

            usedElement = element; // store the element type for vfx effect color
        }
    }

    // used to find the closest target within range
    protected Transform FindClosestTarget()
    {
        Transform target = null;
        var closestDistance = Mathf.Infinity;

        // iterate all enemy object within this range
        foreach (var enemy in GetEnemiesAround(transform, 10))
        {
            var distance = Vector2.Distance(transform.position, enemy.transform.position);

            // update enemy object to the closest 
            if (distance < closestDistance)
            {
                target = enemy.transform;
                closestDistance = distance;
            }
        }

        return target; // return the closest target
    }
}