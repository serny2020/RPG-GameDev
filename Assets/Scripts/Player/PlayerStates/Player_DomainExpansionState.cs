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
    }

    public override void Update()
    {
        base.Update();

        // create domain if player reaches the hightest point and not is levitating state
        if (Vector3.Distance(originalPosition, player.transform.position) >= maxDistanceToGoUp && isLevitating == false)
            Levitate();

        // inside domain formation state
        if (isLevitating)
            
        
            // domain expansion finished
            if (stateTimer < 0)
                stateMachine.ChangeState(player.idleState);
    }

    public override void Exit()
    {
        base.Exit();
        rb.gravityScale = originalGravity;
        isLevitating = false;
        createdDomain = false;
    }

    // method to do the domain formation
    private void Levitate()
    {
        isLevitating = true;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;

        stateTimer = 2;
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