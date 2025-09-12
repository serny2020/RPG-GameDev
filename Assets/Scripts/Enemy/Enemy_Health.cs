using UnityEngine;

public class Enemy_Health : Entity_Health
{
    private Enemy enemy => GetComponent<Enemy>(); // get the enemy

    public override bool TakeDamage(float damage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        if (canTakeDamage == false) return false; // invincible state
        var wasHit =
            base.TakeDamage(damage, elementalDamage, element,
                damageDealer); // catch return value from parent to decide if evasion or if enemy is dead
        if (wasHit == false)
            // return false if enemy is dead or evade the attack, 
            // this is necessary for EntityCombat to reflect attack vfx correctly 
            return false; // make sure enemy dead and exit 
        if (damageDealer.GetComponent<Player>() != null)
            // if attack is detected from player, enter battle state 
            enemy.TryEnterBattleState(damageDealer);

        return true;
    }
}