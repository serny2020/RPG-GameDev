using System.Collections.Generic;
using UnityEngine;

public class Skill_DomainExpansion : Skill_Base
{
    [SerializeField] private GameObject domainPrefab;

    [Header("Slowing Down Upgrade")] [SerializeField]
    private float slowDownPercent = .8f;

    [SerializeField] private float slowDownDomainDuration = 5;

    [Header("Shard Cast Upgrade")] [SerializeField]
    private float shardCastDomainSlowDown = 1;

    [SerializeField] private float shardCastDomainDuration = 8;
    [SerializeField] private int shardsToCast = 10;
    private float spellCastTimer; // default is 0
    private float spellsPerSecond;


    [Header("Time echo cast Upgrade")] [SerializeField]
    private int echoToCast = 8;

    [SerializeField] private float echoCastDomainSlow = 1;
    [SerializeField] private float echoCastDomainDuration = 6;
    [SerializeField] private float healthToRestoreWithEcho = .05f;


    [Header("Domain details")] public float maxDomainSize = 10;
    public float expandSpeed = 3;

    // list to store enemies in the domain 
    private List<Enemy> trappedTargets = new();
    private Transform currentTarget;

    // method check if upgraded is unlocked
    public bool InstantDomain()
    {
        // check if current skill is upgraded
        return upgradeType != SkillUpgradeType.Domain_EchoSpam
               && upgradeType != SkillUpgradeType.Domain_ShardSpam;
    }

    // create domain instance
    public void CreateDomain()
    {
        spellsPerSecond =
            GetSpellsToCast() / GetDomainDuration(); // emit certain number of shards during the domain period 
        var domain = Instantiate(domainPrefab, transform.position, Quaternion.identity); // create instance of domain
        domain.GetComponent<SkillObject_DomainExpansion>().SetupDomain(this); // overwrite with properties 
    }

    // do spell within the domain
    public void DoSpellCasting()
    {
        spellCastTimer -= Time.deltaTime;

        if (currentTarget == null)
            currentTarget = FindTargetInDomain(); // random pick enemy in the domain

        // emit spell if there is a target and cooldown of current spell (spellCastTimer) is over
        if (currentTarget != null && spellCastTimer < 0)
        {
            CastSpell(currentTarget);
            spellCastTimer = 1 / spellsPerSecond; // reset cooldown for next spell
            currentTarget = null;
        }
    }

    // do different spell based on upgrade
    private void CastSpell(Transform target)
    {
        // spell shadows to attack enemies
        if (upgradeType == SkillUpgradeType.Domain_EchoSpam)
        {
            Vector3 offset = Random.value < .5f ? new Vector2(1, 0) : new Vector2(-1, 0);
            skillManager.timeEcho.CreateTimeEcho(target.position +
                                                 offset); // depend on upgrade type, do different time echo attacks
        }

        // spell shard on enemy
        if (upgradeType == SkillUpgradeType.Domain_ShardSpam)
            // create shard and move to the target in the domain
            // CreateRawShard is shard with regular shard skill, params control how it behaves.
            // For domain expansion, closest target is calculated here and passed to CreateRawShard,
            // while for skill shard, closest target is calculated within CreateRawShard
            skillManager.shard.CreateRawShard(target, true);
    }

    // return the duration for domain instance set up
    public float GetDomainDuration()
    {
        if (upgradeType == SkillUpgradeType.Domain_SlowingDown)
            return slowDownDomainDuration;
        else if (upgradeType == SkillUpgradeType.Domain_ShardSpam)
            return shardCastDomainDuration;
        else if (upgradeType == SkillUpgradeType.Domain_EchoSpam)
            return echoCastDomainDuration;

        return 0;
    }

    // return slow multiplier for domain instance set up
    public float GetSlowPercentage()
    {
        if (upgradeType == SkillUpgradeType.Domain_SlowingDown)
            return slowDownPercent;
        else if (upgradeType == SkillUpgradeType.Domain_ShardSpam)
            return shardCastDomainSlowDown;
        else if (upgradeType == SkillUpgradeType.Domain_EchoSpam)
            return echoCastDomainSlow;

        return 0;
    }

    // return total number of casting object based on upgrade type during domain period
    private int GetSpellsToCast()
    {
        if (upgradeType == SkillUpgradeType.Domain_ShardSpam)
            return shardsToCast;
        else if (upgradeType == SkillUpgradeType.Domain_EchoSpam)
            return echoToCast;

        return 0;
    }

    // add enemies inside the domain to list
    public void AddTarget(Enemy targetToAdd)
    {
        trappedTargets.Add(targetToAdd);
    }

    // end of domain expansion, clear enemies inside list and stop slowdown effects 
    public void ClearTargets()
    {
        foreach (var enemy in trappedTargets)
            enemy.StopSlowDown();
        trappedTargets = new List<Enemy>();
    }

    // method improved on one below: 
    // only return target in list that is not dead nor null
    // pick random one
    private Transform FindTargetInDomain()
    {
        trappedTargets.RemoveAll(target => target == null || target.health.isDead);

        if (trappedTargets.Count == 0)
            return null;

        var randomIndex = Random.Range(0, trappedTargets.Count);
        return trappedTargets[randomIndex].transform;
    }
    //
    // // method returns the target inside the domain (list)
    // // used to do spell casting on enemies in domain 
    // private Transform FindTargetInDomain()
    // {
    //     if (trappedTargets.Count == 0) return null;
    //
    //     var randomIndex = Random.Range(0, trappedTargets.Count);
    //     var target = trappedTargets[randomIndex].transform;
    //
    //     // if enemy is killed, target will be null, remove it from list
    //     if (target == null)
    //     {
    //         trappedTargets.RemoveAt(randomIndex);
    //         return null;
    //     }
    //
    //     return target;
    // }
}