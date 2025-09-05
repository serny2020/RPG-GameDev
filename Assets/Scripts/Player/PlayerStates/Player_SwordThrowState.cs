// This state contains two animations: sword throw and sword throw performed 

using UnityEngine;

public class Player_SwordThrowState : PlayerState
{
    private Camera mainCamera; // convert input from mouse position to screen position

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Player_SwordThrowState(Player player, StateMachine stateMachine, string stateName) : base(player,
        stateMachine, stateName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        skillManager.swordThrow.EnableDots(true); // display trajectory dots 

        if (mainCamera != Camera.main)
            mainCamera = Camera.main;
    }

    public override void Update()
    {
        base.Update();
        var directionToMouse = DirectionToMouse(); // get direction to mouse
        player.SetVelocity(0, rb.linearVelocity.y);
        player.HandleFlip(directionToMouse.x); // flip on relative mouse position
        skillManager.swordThrow
            .PredictTrajectory(directionToMouse); // trajectory line is calculated and updated on each frame
        // based on mouse direction

        // sword throw state is the state of aiming target
        // below is logic transiting to sword throw performed state or idle state 
        if (input.Player.Attack.WasPressedThisFrame())
        {
            // go to sword throw state
            animator.SetBool("swordThrowPerformed", true);
            skillManager.swordThrow.EnableDots(false); // disable dots after aiming and throwing sword 
            skillManager.swordThrow.ConfirmTrajectory(directionToMouse); // confirmed target location 
        }

        // skill manager creating sword
        if (input.Player.RangeAttack.WasReleasedThisFrame() || triggerCalled)
            // if either sword throw button is released or sword throw performed animation finished,
            // go to idle state
            stateMachine.ChangeState(player.idleState);
    }

    public override void Exit()
    {
        base.Exit();
        animator.SetBool("swordThrowPerformed",
            false); // exit current sword throw state (aiming) and to throw sword state
        skillManager.swordThrow.EnableDots(false); // disable dots when exit sword throw state (entering idle state)
    }

    // method to get direction from player to mouse position in world
    private Vector2 DirectionToMouse()
    {
        Vector2 playerPosition = player.transform.position;
        // convert mouse position to world position need the method from main camera?
        Vector2 worldMousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);

        var playerDirection = worldMousePosition - playerPosition;
        return playerDirection;
    }
}