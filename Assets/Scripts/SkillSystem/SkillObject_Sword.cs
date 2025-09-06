using UnityEngine;

public class SkillObject_Sword : SkillObject_Base
{
    protected float comebackSpeed = 20;
    protected float maxAllowedDistance = 25; // sword move back if it goes out of this limit


    protected Transform playerTransform; // used to get back sword
    protected bool shouldComeback;
    protected Skill_SwordThrow swordManager;
    protected Rigidbody2D swordRigidbody;

    // method to set the sword always oriented towards target
    protected virtual void Update()
    {
        transform.right = swordRigidbody.linearVelocity; // pointing direction 
        HandleComeback(); // sword coming back if bool value shouldComeback is true, otherwise do projectile above
    }

    // method to simulate stick on object and create damage 
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        StopSword(collision);
        DamageEnemiesInRadius(transform, 1);
    }

    public virtual void SetupSword(Skill_SwordThrow swordManager, Vector2 direction)
    {
        swordRigidbody = GetComponent<Rigidbody2D>();
        swordRigidbody.linearVelocity = direction; // set sword moving direction

        this.swordManager = swordManager;

        playerTransform = swordManager.transform.root; // used to get back sword
        playerStats = swordManager.player.stats;
        damageScaleData = swordManager.damageScaleData;
    }

    public void GetSwordBackToPlayer()
    {
        shouldComeback = true;
    }

    protected void StopSword(Collider2D collision)
    {
        swordRigidbody.simulated = false; // freeze to simulate stick
        transform.parent = collision.transform; // if hit on enemy stick on it,
        // set up layer in unity to decide which object it can stick on 
    }

    // method to get back sword
    protected void HandleComeback()
    {
        var distance =
            Vector2.Distance(transform.position, playerTransform.position); // get distance of flying sword to player
        if (distance > maxAllowedDistance)
            GetSwordBackToPlayer(); // sword should go back automatically if move out of limit

        if (shouldComeback == false) return; // back sword not triggered, do projectile 

        // moving sword back to player
        // last param set up speed makes animation frame rate independent 
        transform.position =
            Vector2.MoveTowards(transform.position, playerTransform.position, comebackSpeed * Time.deltaTime);

        if (distance < 0.5f)
            Destroy(gameObject); // destroy sword when move close enough to player
    }
}