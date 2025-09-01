using UnityEngine;

public class SkillObject_Base : MonoBehaviour
{
    [SerializeField] protected LayerMask whatIsEnemy;
    [SerializeField] protected Transform targetCheck;
    [SerializeField] protected float checkRadius = 1;

    protected virtual void OnDrawGizmos()
    {
        if (targetCheck == null) targetCheck = transform; // assign to the current object if not assigned in unity
        // detecting enemy 
        Gizmos.DrawWireSphere(targetCheck.position, checkRadius);
    }

    protected Collider2D[] EnemiesAround(Transform t, float radius)
    {
        // detecting enemies within the radius of the current position 
        return Physics2D.OverlapCircleAll(t.position, radius, whatIsEnemy);
    }

    // perform damage within the radius of current position
    protected void DamageEnemiesInRadius(Transform t, float radius)
    {
        // iterate all enemies within listed range of position
        foreach (var target in EnemiesAround(t, radius))
        {
            var damageable = target.GetComponent<IDamageable>();
            if (damageable == null) continue; // skip non-damageable object
            // do damage, 1 point off physical damage, 1 point off elemental damage,
            // use current object's location (transform) as attacker 
            damageable.TakeDamage(1, 1, ElementType.None, transform);
        }
    }

    // used to find the closest target within range
    protected Transform FindClosestTarget()
    {
        Transform target = null;
        var closestDistance = Mathf.Infinity;

        // iterate all enemy object within this range
        foreach (var enemy in EnemiesAround(transform, 10))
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