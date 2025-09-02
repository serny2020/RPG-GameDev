using UnityEngine;

public class Entity_Combat : MonoBehaviour
{
    public Collider2D[] targetColliders; // dynamic list to store attacked targets

    [Header("Target detection")] [SerializeField]
    private Transform targetCheck;

    [SerializeField] private float targetCheckRadius;
    [SerializeField] private LayerMask whatIsTarget;

    [Header("Status effect details")] [SerializeField]
    private float defaultDuration = 3;

    [SerializeField] private float chillSlowMultiplier = 0.2f;
    [SerializeField] private float electrifyChargeBuildUp = 0.4f;
    [Space] [SerializeField] private float fireScale = 0.8f;
    [Space] [SerializeField] private float lightningScale = 2.5f;
    public DamageScaleData basicAttackScale; // class holds different damage factors 
    private Entity_Stats stats; // damage properties from attacker (current object)


    private Entity_VFX vfx;

    private void Awake()
    {
        vfx = GetComponent<Entity_VFX>(); // get the vfx component to display the hit effect
        stats = GetComponent<Entity_Stats>();
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(targetCheck.position, targetCheckRadius);
    }

    public void PerformAttack()
    {
        GetDetectedColliders();

        // apply attack to each item in the list
        foreach (var target in targetColliders)
        {
            var damageable = target.GetComponent<IDamageable>();
            if (damageable == null) continue; // skip if noting return to avoid null reference below

            // instantiate damage factor class
            // passing current entity status, and class of damage scale factors 
            var effectData = new ElementalEffectData(stats, basicAttackScale);

            bool isCrit;
            var damage = stats.GetPhysicalDamage(out isCrit);
            var elementalDamage =
                stats.GetElementalDamage(
                    out var element,
                    .6f); // get the elemental properties and element type from the out parameter of current object
            // passing the current object information to TakeDamage through transform 
            var targetGotHit = damageable.TakeDamage(damage, elementalDamage, element, transform);

            // display elemental effects 
            if (element != ElementType.None)
                // ApplyStatusEffect(target.transform, element); // old ways of doing damage, now encapsulate factors in a class
                target.GetComponent<Entity_StatusHandler>().ApplyStatusEffect(element, effectData);

            if (targetGotHit)
            {
                vfx.UpdateOnHitColor(element);
                // play vfx only when target got hit, added chance of evasion
                vfx.CreateOnHitVFX(target.transform, isCrit); // display on hit vfx effect
            }

            // Debug.Log("Attacking " + target.name);
            // var targetHealth = target.GetComponent<Entity_Health>();
            // passing current object location to the target
            // targetHealth?.TakeDamage(damage, transform); // reduce points from health object 
        }
    }

    protected Collider2D[] GetDetectedColliders()
    {
        // cast ray to get the target attacked
        targetColliders = Physics2D.OverlapCircleAll(targetCheck.position, targetCheckRadius, whatIsTarget);
        return targetColliders;
    }

    // apply the special element effect
    // update: refactored this method to Entity_StatusHandler

    // public void ApplyStatusEffect(Transform target, ElementType element, float scaleFactor = 1)
    // {
    //     var statusHandler = target.GetComponent<Entity_StatusHandler>();
    //
    //     if (statusHandler == null) return;
    //
    //     if (element == ElementType.Ice && statusHandler.CanBeApplied(ElementType.Ice))
    //         // ice effect reduce speed 
    //         statusHandler.ApplyChilledEffect(defaultDuration, chillSlowMultiplier);
    //
    //     if (element == ElementType.Fire && statusHandler.CanBeApplied(ElementType.Fire))
    //     {
    //         // fire effect generate consistent damage over duration 
    //         scaleFactor = fireScale;
    //         var fireDamge = stats.offense.fireDamage.GetValue() * scaleFactor;
    //         statusHandler.ApplyBurnEffect(defaultDuration, fireDamge);
    //     }
    //
    //     if (element == ElementType.Lightning && statusHandler.CanBeApplied(ElementType.Lightning))
    //     {
    //         scaleFactor = lightningScale;
    //         var LightningDamage = stats.offense.lightningDamage.GetValue() * scaleFactor;
    //         statusHandler.ApplyElectrifyEffect(defaultDuration, LightningDamage, electrifyChargeBuildUp);
    //     }
    // }
}