using System;
using UnityEngine;

public class SkillObject_Shard : SkillObject_Base
{
    [SerializeField] private GameObject vfxPrefab;
    private Skill_Shard shardManager; // class has player status and scale factor for calculating damages to enemy 
    private float speed;

    private Transform target; // var to hold the closet target

    private void Update()
    {
        if (target == null) return; // no closest target

        // moving shard toward target
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
    }

    // trigger damage if there is collision detected from enemy 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() == null) return; // skip object if it is not enemy 
        Explode(); // do damage
    }

    public event Action OnExplode; // event used to set cooldown if any enemy trigger shard explosion 

    // method initialize the closest target and moving speed
    public void MoveTowardClosestTarget(float speed)
    {
        target = FindClosestTarget();
        this.speed = speed;
    }

    public void SetupShard(Skill_Shard shardManager)
    {
        this.shardManager = shardManager; // get the information of attacker

        playerStats = shardManager.player.stats; // current attacker (shard)
        damageScaleData = shardManager.damageScaleData; // damage factor


        var detonationTime = shardManager.GetDetonationTime();
        // calling explosion with delay
        Invoke(nameof(Explode), detonationTime);
    }

    public void Explode()
    {
        DamageEnemiesInRadius(transform, checkRadius); // reducing health point of enemy
        Instantiate(vfxPrefab, transform.position, Quaternion.identity); // play explosion prefab animation 

        OnExplode?.Invoke(); // trigger event and notify cooldown
        Destroy(gameObject); // destroy the shard prefab instance when explosion,
        // gameObject is current instance that script is running on. 
        // Destroying prefab data is prohibited  
    }
}