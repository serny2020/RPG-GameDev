using System.Collections;
using UnityEngine;

public class Skill_Shard : Skill_Base
{
    [SerializeField] private GameObject shardPrefab;
    [SerializeField] private float detonationTime = 2;

    [Header("Moving Shard Upgrade")] [SerializeField]
    private float ShardSpeed = 7;

    [Header("Multicast Shard Upgrade")] [SerializeField]
    private int maxCharges = 3; // number of shard per batch 

    [SerializeField] private int currentCharges;
    [SerializeField] private bool isRecharging;

    private SkillObject_Shard currentShard; // used to hold shard object

    protected override void Awake()
    {
        base.Awake();
        currentCharges = maxCharges; // default charging value (number of shards within batch)
    }

    // method doing regular shard
    public void CreateShard()
    {
        // catch the instance of prefab object for destroying it
        var shard = Instantiate(shardPrefab, transform.position,
            Quaternion.identity); // create instance of shard at current location
        currentShard = shard.GetComponent<SkillObject_Shard>();
        currentShard.SetupShard(detonationTime); // explosion 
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
    }

    private void HandleShardRegular()
    {
        CreateShard(); // immobile shard 
        SetSkillOnCooldown();
    }

    private void HandleShardMoving()
    {
        CreateShard();
        currentShard.MoveTowardClosestTarget(ShardSpeed);

        SetSkillOnCooldown(); // cooldown time for each shard fire
    }

    private void HandleShardMulticast()
    {
        if (currentCharges <= 0) return;
        CreateShard();
        currentShard.MoveTowardClosestTarget(ShardSpeed);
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
}