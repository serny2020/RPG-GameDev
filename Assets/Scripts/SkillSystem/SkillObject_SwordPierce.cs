using UnityEngine;

public class SkillObject_SwordPierce : SkillObject_Sword
{
    private int amountToPierce;

    public override void SetupSword(Skill_SwordThrow swordManager, Vector2 direction)
    {
        base.SetupSword(swordManager, direction);
        amountToPierce = swordManager.pierceAmount;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        var groundHit = collision.gameObject.layer == LayerMask.NameToLayer("Ground"); // if hit on ground

        if (amountToPierce <= 0 || groundHit)
        {
            // create damage 
            DamageEnemiesInRadius(transform, .3f);
            // stop sword
            StopSword(collision);
            return;
        }

        amountToPierce--;
        DamageEnemiesInRadius(transform, .3f);
    }
}