using System.Collections;
using UnityEngine;

public class Skill_Shard : Skill_Base
{
    [SerializeField] private GameObject shardPrefab;
    [SerializeField] private float detonationTime = 2;

    [Header("Moving Shard Upgrade")] [SerializeField]
    private float shardSpeed = 7;

    [Header("Multicast Shard Upgrade")] [SerializeField]
    private int maxCharges = 3; // number of shard per batch 

    [SerializeField] private int currentCharges;
    [SerializeField] private bool isRecharging;

    [Header("Teleport Shard Upgrade")] [SerializeField]
    private float shardExistDuration = 10; // shard existing time for teleport 

    [SerializeField] private float savedHealthPercent;

    private SkillObject_Shard currentShard; // used to hold shard object, indicating attacker properties 

    [Header("Health Rewind Shard Upgrade")]
    private Entity_Health playerHealth; // for teleport hp rewind 

    protected override void Awake()
    {
        base.Awake();
        currentCharges = maxCharges; // default charging value (number of shards within batch)
        playerHealth = GetComponentInParent<Entity_Health>();
    }

    // method generates shard duration depending on upgarde type
    public float GetDetonationTime()
    {
        if (Unlocked(SkillUpgradeType.Shard_Teleport) || Unlocked(SkillUpgradeType.Shard_TeleportHpRewind))
            return shardExistDuration; // teleport shard duration
        return detonationTime; // explosive shard
    }

    // method doing regular shard
    // this shard creation is used when shard as base skill
    public void CreateShard()
    {
        var detonationTime = GetDetonationTime(); // get duration of shard based on upgrade type
        // catch the instance of prefab object for destroying it
        var shard = Instantiate(shardPrefab, transform.position,
            Quaternion.identity); // create instance of shard at current location
        currentShard = shard.GetComponent<SkillObject_Shard>(); // used to set up value for this shard
        currentShard.SetupShard(this); // explosion, passing current object with all data
        if (Unlocked(SkillUpgradeType.Shard_Teleport) || Unlocked(SkillUpgradeType.Shard_TeleportHpRewind))
            currentShard.OnExplode += ForceCooldown; // subscribe to do cooldown 
    }

    // create shard for shard dashing
    // create different set up value shard 
    // param target is used by domain expansion, moving shard to the closest target within the domain
    // param shardsCanMove is used by domain expansion, since this function is sharded with two skills, this param separate
    // the two. Default is false if used by skill shard, not passing it as part of param
    public void CreateRawShard(Transform target = null, bool shardsCanMove = false)
    {
        // check if corresponding skill upgrade tag in unlocked
        var canMove = shardsCanMove != false
            ? shardsCanMove
            : Unlocked(SkillUpgradeType.Shard_MoveToEnemy) || Unlocked(SkillUpgradeType.Shard_Multicast);

        var shard = Instantiate(shardPrefab, transform.position, Quaternion.identity); // create raw shard,
        shard.GetComponent<SkillObject_Shard>()
            .SetupShard(this, detonationTime, canMove, shardSpeed, target); // set up values 
    }

    private void ForceCooldown()
    {
        if (OnCooldown() == false)
        {
            SetSkillOnCooldown();
            currentShard.OnExplode -= ForceCooldown; // cooldown finished, reset event
        }
    }

    // method switching different type of upgrades
    public override void TryUseSkill()
    {
        if (CanUseSkill() == false) return; // locked base skill
        if (Unlocked(SkillUpgradeType.Shard))
            HandleShardRegular(); // do regular shard
        if (Unlocked(SkillUpgradeType.Shard_MoveToEnemy))
            HandleShardMoving(); // do moving shard 
        if (Unlocked(SkillUpgradeType.Shard_Multicast))
            HandleShardMulticast(); // do multi shard attack
        if (Unlocked(SkillUpgradeType.Shard_Teleport))
            HandleShardTeleport(); // do teleport 
        if (Unlocked(SkillUpgradeType.Shard_TeleportHpRewind))
            HandleShardHealthRewind(); // do teleport rewind
    }

    private void HandleShardRegular()
    {
        CreateShard(); // immobile shard 
        SetSkillOnCooldown();
    }

    private void HandleShardMoving()
    {
        CreateShard();
        currentShard.MoveTowardClosestTarget(shardSpeed);

        SetSkillOnCooldown(); // cooldown time for each shard fire
    }

    private void HandleShardMulticast()
    {
        if (currentCharges <= 0) return;
        CreateShard();
        currentShard.MoveTowardClosestTarget(shardSpeed);
        currentCharges--; // reduce charge count of current batch 
        if (isRecharging == false)
            StartCoroutine(ShardRechargeCo());
    }

    // coroutine to create cooldown effect between each batch of multicast shard
    private IEnumerator ShardRechargeCo()
    {
        isRecharging = true;
        while (currentCharges < maxCharges)
        {
            yield return new WaitForSeconds(cooldown);
            currentCharges++;
        }

        isRecharging = false;
    }

    public void HandleShardTeleport()
    {
        if (currentShard == null)
        {
            CreateShard();
        }
        else
        {
            SwapPlayerAndShard();
            SetSkillOnCooldown(); // cooldown after swap position 
        }
    }

    // helper method to swap player and shard
    private void SwapPlayerAndShard()
    {
        var shardPosition = currentShard.transform.position;
        var playerPosition = player.transform.position;

        currentShard.transform.position = playerPosition; // move shard to player's position
        currentShard.Explode(); // detonate shard

        player.TeleportPlayer(shardPosition); // move player to shard position
    }

    // method for teleport and rewind
    private void HandleShardHealthRewind()
    {
        if (currentShard == null)
        {
            CreateShard();
            savedHealthPercent = playerHealth.GetHealthPercent(); // save health before teleport
        }
        else
        {
            SwapPlayerAndShard();
            playerHealth.SetHealthToPercent(savedHealthPercent); // restore health to the point before teleport
            SetSkillOnCooldown();
        }
    }
}