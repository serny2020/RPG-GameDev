using UnityEngine;

public class Enemy_BattleState : EnemyState
{
    private Transform player; // to get the player location by ray cast 
    private Transform lastTarget; // used to record the last target for player shadow skill

    public Enemy_BattleState(Enemy enemy, StateMachine stateMachine, string animatorStateBoolName) : base(enemy,
        stateMachine, animatorStateBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        // if (player == null)
        //     player = enemy.player; // initial player object when enter this battle state
        // // get the player location 
        // if (player == null)
        //     // player = GameObject.Find("Player").transform // costly operation
        //     player = enemy.PlayerDetected().transform; // use ray cast to get player

        UpdateBattleTimer(); // start timer if enter battle mode by getting attack from back 
        if (player == null)
            player = enemy.GetPlayerReference();
        // hop back if player is too close
        if (ShouldRetreat())
        {
            rb.linearVelocity =
                new Vector2(enemy.retreatVelocity.x * enemy.activeSlowMultiplier - DirectionToPlayer(),
                    enemy.retreatVelocity.y); // jump back
            enemy.HandleFlip(DirectionToPlayer()); // change direction to player
        }
    }

    public override void Update()
    {
        base.Update();
        // set the time of meeting player last time
        if (enemy.PlayerDetected() == true)
        {
            UpdateTargetIfNeeded(); // for shadow skill, changing enemy's target to the shadow if detected 
            UpdateBattleTimer();
        }

        if (BattleTimeIsOver())
            // change to idle after forget time
            stateMachine.ChangeState(enemy.idleState);
        // perform action of battle state 
        if (WithinAttackRange() && enemy.PlayerDetected() == true)
            // attack if within range and player is in the same direction 
            stateMachine.ChangeState(enemy.attackState);

        else
            // move towards player in the x direction
            enemy.SetVelocity(enemy.GetBattleMoveSpeed() * DirectionToPlayer(), rb.linearVelocity.y);
    }

    // set forget time when player disappear from range
    private bool BattleTimeIsOver()
    {
        return Time.time > enemy.lastTimeWasInBattle + enemy.battleTimeDuration;
    }

    private void UpdateBattleTimer()
    {
        enemy.lastTimeWasInBattle = Time.time;
    }

    private bool WithinAttackRange()
    {
        return DistanceToPlayer() < enemy.attackDistance;
        // return true if player is with attack range
    }

    // return the distance to the player
    private float DistanceToPlayer()
    {
        if (player == null) return float.MaxValue;
        // range of detection is a circle (from negative to positive) 
        return Mathf.Abs(player.position.x - enemy.transform.position.x);
    }

    // check the direction of player
    private int DirectionToPlayer()
    {
        if (player == null) return 0;
        return player.position.x > enemy.transform.position.x ? 1 : -1;
    }

    // check if player is too close
    private bool ShouldRetreat()
    {
        return DistanceToPlayer() < enemy.minRetreatDistance;
    }

    // method to change current target
    // used for player shadow skill
    public void UpdateTargetIfNeeded()
    {
        if (enemy.PlayerDetected() == false) return;

        // if there is a shadow created 
        // swap the player and shadow as the enemy target 
        var newTarget = enemy.PlayerDetected().transform;

        if (newTarget != lastTarget)
        {
            lastTarget = newTarget;
            player = newTarget;
        }
    }
}