using UnityEngine;

public class Entity_Health : MonoBehaviour
{
    [SerializeField] protected float maxHp = 100;
    [SerializeField] protected bool isDead;

    // takeDamage method takes damage point and location of object doing the attack
    public virtual void TakeDamage(float damage, Transform damageDealer)
    {
        if (isDead) return;
        ReduceHp(damage);
    }

    protected void ReduceHp(float damage)
    {
        maxHp -= damage;
        if (maxHp < 0) Die();
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Entity died!");
    }
}