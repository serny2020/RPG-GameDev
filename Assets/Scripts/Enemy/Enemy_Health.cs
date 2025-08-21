using UnityEngine;

public class Enemy_Health : Entity_Health
{
    private Enemy enemy => GetComponent<Enemy>(); // get the enemy

    public override void TakeDamage(float damage, Transform damageDealer)
    {
        base.TakeDamage(damage, damageDealer); // deduct health when damage
        if (isDead) return; // make sure enemy dead and exit 
        if (damageDealer.GetComponent<Player>() != null)
            // if attack is detected from player, enter battle state 
            enemy.TryEnterBattleState(damageDealer);
    }
}