using UnityEngine;

public class Object_Chest : MonoBehaviour, IDamageable
{
    [Header("Open Details")] [SerializeField]
    protected Vector2 knockback; // animation when opening the chest

    private Rigidbody2D rb => GetComponentInChildren<Rigidbody2D>();
    private Animator animator => GetComponentInChildren<Animator>();
    private Entity_VFX entityVfx => GetComponent<Entity_VFX>(); // flash material when chest got hit

    public bool TakeDamage(float damage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        entityVfx.PlayOnDamageVfx();
        animator.SetBool("openChest", true); // play open chest animation 
        rb.linearVelocity = knockback; // hop back when chest gets hit
        rb.angularVelocity = Random.Range(-200f, 200f); // rotation value around y axis 
        return true;
    }
}