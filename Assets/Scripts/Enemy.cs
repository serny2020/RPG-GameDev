using UnityEngine;

public class Enemy : Entity
{
    [Header("Movement details")] public float idleTime = 2;
    public float moveSpeed = 1.4f;

    [Range(0, 2)] public float MoveAnimSpeedMultiplier = 1f; // set animation walking speed
    public Enemy_AttackState attackState;

    // define all the enemy states here
    public Enemy_IdleState idleState;
    public Enemy_MoveState moveState;
}