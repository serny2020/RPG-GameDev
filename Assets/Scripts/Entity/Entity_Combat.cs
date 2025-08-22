using UnityEngine;

public class Entity_Combat : MonoBehaviour
{
    public float damage = 10;
    public Collider2D[] targetColliders; // dynamic list to store attacked targets

    [Header("Target detection")] [SerializeField]
    private Transform targetCheck;

    [SerializeField] private float targetCheckRadius;
    [SerializeField] private LayerMask whatIsTarget;

    private Entity_VFX vfx;

    private void Awake()
    {
        vfx = GetComponent<Entity_VFX>(); // get the vfx component to display the hit effect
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
            var targetGotHit = damageable.TakeDamage(damage, transform);
            if (targetGotHit)
                // play vfx only when target got hit, added chance of evasion
                vfx.CreateOnHitVFX(target.transform); // display on hit vfx effect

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
}