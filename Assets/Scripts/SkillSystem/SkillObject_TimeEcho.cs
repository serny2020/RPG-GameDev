using UnityEngine;

public class SkillObject_TimeEcho : SkillObject_Base
{
    [SerializeField] private float wispMoveSpeed = 15; // wisp moving speed
    [SerializeField] private GameObject onDeathVfx; // play death vfx
    [SerializeField] private LayerMask whatIsGround; // used to avoid object horizontal sliding 
    private bool shouldMoveToPlayer; // for healing wisp
    private Transform playerTransform; // used to get player location
    private Skill_TimeEcho echoManager;
    private TrailRenderer wispTrail; // for wisp healing 
    private Entity_Health playerHealth; // healing wisp restoring player health
    private SkillObject_Health echoHealth;
    private Player_SkillManager skillManager;
    private Entity_StatusHandler statusHandler;

    public int maxAttacks { get; private set; } // number of combo attacks


    public void SetupEcho(Skill_TimeEcho echoManager)
    {
        this.echoManager = echoManager;
        // assign damage related properties 
        playerStats = echoManager.player.stats;
        damageScaleData = echoManager.damageScaleData;
        maxAttacks =
            echoManager.GetMaxAttacks(); // decide single or multiple attacks, automated by SkillObject_AnimationTrigger events
        playerTransform = echoManager.transform.root; // get player location for healing wisp
        playerHealth = echoManager.player.health;
        skillManager = echoManager.skillManager;
        statusHandler = echoManager.player.statusHandler;


        Invoke(nameof(HandleDeath), echoManager.GetTimeEchoDuration()); // end of shadow
        FlipToTarget(); // change shadow direction
        // number of attack combo

        echoHealth = GetComponent<SkillObject_Health>(); // for heal wisp to restore player health
        wispTrail = GetComponentInChildren<TrailRenderer>(); // used to set properties for healing wisp
        wispTrail.gameObject.SetActive(false); // disable the wispTrail on initialization 


        anim.SetBool("canAttack", maxAttacks > 0); // play combo attack animation
    }

    private void Update()
    {
        if (shouldMoveToPlayer)
        {
            HandleWispMovement();
        }
        else
        {
            anim.SetFloat("yVelocity", rb.linearVelocity.y);
            StopHorizontalMovement();
        }
    }

    // method plays shadow cloud vfx and destroy the shadow
    public void HandleDeath()
    {
        Instantiate(onDeathVfx, transform.position, Quaternion.identity); // display smoke cloud vfx

        // if any of the wisp skill is upgraded, turn shadow to wisp
        if (echoManager.ShouldBeWisp())
            TurnIntoWisp();
        else
            Destroy(gameObject); // destroy the shadow
    }

    // method moving wisp to player and restore the health
    private void HandleWispMovement()
    {
        // moving wisp toward player
        transform.position =
            Vector2.MoveTowards(transform.position, playerTransform.position, wispMoveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, playerTransform.position) < .5f)
        {
            HandlePlayerTouch(); // restore health, reduce skill cooldowns, reset elemental effects
            Destroy(gameObject); // distroy instance of wisp
        }
    }

    // method to restore player health for healing wisp
    private void HandlePlayerTouch()
    {
        // restore health if corresponding skill is upgraded
        var healAmount = echoHealth.lastDamageTaken * echoManager.GetPercentOfDamageHealed();
        playerHealth.IncreaseHealth(healAmount);

        // restore cooldown for all skills
        var amountInSeconds = echoManager.GetCooldownReduceInSeconds();
        skillManager.ReduceAllSkillCooldownBy(amountInSeconds);

        // remove all element effects
        if (echoManager.CanRemoveNegativeEffects())
            statusHandler.RemoveAllNegativeEffects();
    }


    // method to turn shadow to wisp
    private void TurnIntoWisp()
    {
        shouldMoveToPlayer = true; // set variable of moving to player to true
        anim.gameObject.SetActive(false); // turn off shadow
        wispTrail.gameObject.SetActive(true); // turn on wisp
        rb.simulated =
            false; // Turn off rigidbody simulation when the shadow turns into a wisp, allowing the wisp to move through objects.
    }

    // stop horizontal movement if object is standing on the ground to prevent sliding 
    private void StopHorizontalMovement()
    {
        var hit = Physics2D.Raycast(transform.position, Vector2.down, 1.5f, whatIsGround);
        if (hit.collider != null)
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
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

    // used by multiple chance echo to flip direction of always facing the enemy 
    private void FlipToTarget()
    {
        var target = FindClosestTarget();
        if (target == null) return;

        if (target.position.x < transform.position.x)
            transform.Rotate(0, 180, 0); // flip shadow direction when it changes to the other side of enemy
    }
}