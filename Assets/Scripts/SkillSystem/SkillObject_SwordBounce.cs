using System.Collections.Generic;
using UnityEngine;

public class SkillObject_SwordBounce : SkillObject_Sword
{
    [SerializeField] private float bounceSpeed = 15;
    private int bounceCount;

    private Collider2D[] enemyTargets; // collect all neighbor enemies of the first hit target
    private Transform nextTarget;
    private List<Transform> selectedBefore = new(); // track visited enemies 

    protected override void Update()
    {
        animator.SetTrigger("spin"); // play animation when hit target
        HandleComeback();
        HandleBounce();
    }

    // method do the bounce 
    private void HandleBounce()
    {
        if (nextTarget == null) return;

        transform.position = Vector2.MoveTowards(transform.position, nextTarget.position, bounceSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, nextTarget.position) <= 0.75f)
        {
            DamageEnemiesInRadius(transform, 1); // do damage to first enemy encountered
            BounceToNextTarget(); // move to next

            if (bounceCount == 0 || nextTarget == null)
            {
                nextTarget = null;
                GetSwordBackToPlayer();
            }
        }
    }

    // method to set up bounce sword properties 
    public override void SetupSword(Skill_SwordThrow swordManager, Vector2 direction)
    {
        base.SetupSword(swordManager, direction);
        bounceCount = swordManager.bounceCount;
        bounceSpeed = swordManager.bounceSpeed;
    }

    // method initiate enemyTargets array by collecting all nearby enemies of the first hit
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (enemyTargets == null)
        {
            enemyTargets = GetEnemiesAround(transform, 10);
            swordRigidbody.simulated =
                false; // stop moving at the current hit target while still playing spin animation
        }

        // do damage
        DamageEnemiesInRadius(transform, 1);
        if (enemyTargets.Length <= 1 || bounceCount == 0)
            GetSwordBackToPlayer();
        else
            // BounceToNextTarget();
            nextTarget = GetNextTarget();
    }

    // visited next target and decrease bounce count
    private void BounceToNextTarget()
    {
        nextTarget =
            GetNextTarget(); // next target is randomly picked from a list of valid targets excluding visited one
        bounceCount--;
    }

    // method pick random nearby enemies as the next target
    // exclude the current hit target by setting nextTarget to selectedBefore 
    private Transform GetNextTarget()
    {
        var validTargets = GetValidTargets();
        var randomIndex = Random.Range(0, validTargets.Count);
        var nextTarget = validTargets[randomIndex]; // pick one live target
        selectedBefore.Add(nextTarget); // mark current enemy as visited (hit)
        return nextTarget;
    }


    // collect live enemies in enemyTarget array of the current frame 
    private List<Transform> GetAliveTargets()
    {
        var aliveTargets = new List<Transform>();

        foreach (var enemy in enemyTargets)
            if (enemy != null)
                aliveTargets.Add(enemy.transform);

        return aliveTargets;
    }

    // method preparing for next hit target 
    // ensure all targets within range got hit once in each round
    private List<Transform> GetValidTargets()
    {
        var validTargets = new List<Transform>();
        var aliveTargets = GetAliveTargets(); // get enemies still alive

        foreach (var enemy in aliveTargets)
            // collect all next valid target,
            // valid target should be live and unvisited before
            if (enemy != null && selectedBefore.Contains(enemy.transform) == false)
                validTargets.Add(enemy.transform);

        if (validTargets.Count > 0)
        {
            return validTargets;
        }
        else
        {
            // no valid enemies of the current round
            // reset selectedBefore preparing for next round 
            selectedBefore.Clear();
            return aliveTargets;
        }
    }
}