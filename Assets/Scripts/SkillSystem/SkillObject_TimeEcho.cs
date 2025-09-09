using UnityEngine;

public class SkillObject_TimeEcho : SkillObject_Base
{
    [SerializeField] private GameObject onDeathVfx; // play death vfx
    [SerializeField] private LayerMask whatIsGround; // used to avoid object horizontal sliding 
    private Skill_TimeEcho echoManager;

    public int maxAttacks { get; private set; } // number of combo attacks

    public void SetupEcho(Skill_TimeEcho echoManager)
    {
        this.echoManager = echoManager;
        // assign damage related properties 
        playerStats = echoManager.player.stats;
        damageScaleData = echoManager.damageScaleData;

        // number of attack combo
        maxAttacks = echoManager.GetMaxAttacks();

        FlipToTarget(); // change shadow direction

        anim.SetBool("canAttack", maxAttacks > 0); // play combo attack animation
        Invoke(nameof(HandleDeath), echoManager.GetTimeEchoDuration()); // end of shadow
    }

    private void Update()
    {
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    // stop horizontal movement if object is standing on the ground to prevent sliding 
    private void StopHorizontalMovement()
    {
        var hit = Physics2D.Raycast(transform.position, Vector2.down, 1.5f, whatIsGround);
        if (hit.collider != null)
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    // method plays shadow cloud vfx and destroy the shadow
    public void HandleDeath()
    {
        Instantiate(onDeathVfx, transform.position, Quaternion.identity); // display shadow cloud vfx
        Destroy(gameObject); // destroy the shadow
    }

    // method of creating duplicate on the opposite side by chance 
    // if event of attackTrigger is invoked in the animation (enemy is attacked)
    public void PerformAttack()
    {
        DamageEnemiesInRadius(targetCheck, 1);

        if (targetGotHit == false)
            return; // targetGotHit is variable set in DamageEnemiesInRadius indicating if enemy is hit by target

        var canDuplicate = Random.value < echoManager.GetDuplicateChance();
        float xOffset =
            transform.position.x < lastTarget.transform.position.x ? 1 : -1; // set x to the other side of enemy

        if (canDuplicate)
            echoManager.CreateTimeEcho(lastTarget.position + new Vector3(xOffset, 0, 0));
    }

    private void FlipToTarget()
    {
        var target = FindClosestTarget();
        if (target == null) return;

        if (target.position.x < transform.position.x)
            transform.Rotate(0, 180, 0); // flip shadow direction when it changes to the other side of enemy
    }
}