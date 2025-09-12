using Unity.VisualScripting;
using UnityEngine;

public class SkillObject_SwordSpin : SkillObject_Sword
{
    private int maxDistance;
    private float attacksPerSecond;
    private float attackTimer; // default value is 0


    protected override void Update()
    {
        HandleAttack();
        HandleStopping();
        HandleComeback();
    }

    private void HandleStopping()
    {
        var distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer > maxDistance &&
            rb.simulated == true)
            rb.simulated = false; // stop moving if it goes out of distance limit
    }

    private void HandleAttack()
    {
        attackTimer -= Time.deltaTime;

        // perform damage if passed the cooldown time of current spin is ready
        if (attackTimer < 0)
        {
            DamageEnemiesInRadius(transform, 1);
            // reset cooldown for next attack
            attackTimer = 1 / attacksPerSecond; // jump to next frame to balance out damage 
        }
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        rb.simulated = false; // simply stop sword if hit on object
    }

    // StopSword(collision);
    public override void SetupSword(Skill_SwordThrow swordManager, Vector2 direction)
    {
        base.SetupSword(swordManager, direction);

        anim?.SetTrigger("spin"); // go to spin state

        maxDistance = swordManager.maxDistance;
        attacksPerSecond = swordManager.attackPerSecond;
        Invoke(nameof(GetSwordBackToPlayer), swordManager.maxSpinDuration); // go back if time exceed limit
    }
}