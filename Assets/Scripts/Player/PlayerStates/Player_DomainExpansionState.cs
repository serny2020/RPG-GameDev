using UnityEngine;

public class Player_DomainExpansionState : PlayerState
{
    private Vector2 originalPosition;
    private float originalGravity;
    private float maxDistanceToGoUp;

    private bool isLevitating;

    private bool createdDomain;


    public Player_DomainExpansionState(Player player, StateMachine stateMachine, string stateName) : base(player,
        stateMachine, stateName)
    {
    }


    public override void Enter()
    {
        base.Enter();

        originalPosition = player.transform.position;
        originalGravity = rb.gravityScale;
        maxDistanceToGoUp = GetAvailableRiseDistance();

        player.SetVelocity(0, player.riseSpeed); // jump
        player.health.SetCanTakeDamage(false); // invincible when perform domain expansion 
    }

    public override void Update()
    {
        base.Update();

        // create domain if player reaches the hightest point and not is levitating state
        if (Vector3.Distance(originalPosition, player.transform.position) >= maxDistanceToGoUp && isLevitating == false)
            Levitate();

        // inside domain formation state
        if (isLevitating)
        {
            skillManager.domainExpansion.DoSpellCasting(); // spell casting on each enemy in domain
            // domain expansion finished
            if (stateTimer < 0)
            {
                isLevitating = false; // not in levitating state, set back to normal 
                rb.gravityScale = originalGravity; // player back to ground 
                stateMachine.ChangeState(player.idleState);
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
        createdDomain = false;
        player.health.SetCanTakeDamage(true); 
    }

    // method to do the domain formation
    private void Levitate()
    {
        isLevitating = true;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;

        stateTimer = skillManager.domainExpansion.GetDomainDuration(); // duration varies depending on upgrade
        // get levitation duration

        if (createdDomain == false)
        {
            createdDomain = true;
            // skill manager create skill object domain
            skillManager.domainExpansion.CreateDomain();
        }
    }


    // method returns the max jump height
    // used to trigger createDomain function, when player jump and reaches the hightest point
    private float GetAvailableRiseDistance()
    {
        var hit =
            Physics2D.Raycast(player.transform.position, Vector2.up, player.riseMaxDistance, player.whatIsGround);

        return hit.collider != null
            ? hit.distance - 1
            : player.riseMaxDistance; // set jump distance to ceiling height if player is blocked while jumping
    }
}