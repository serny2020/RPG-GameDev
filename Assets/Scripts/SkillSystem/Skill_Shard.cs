using UnityEngine;

public class Skill_Shard : Skill_Base
{
    [SerializeField] private GameObject shardPrefab;
    [SerializeField] private float detonationTime = 2;

    public void CreateShard()
    {
        // catch the instance of prefab object for destroying it
        var shard = Instantiate(shardPrefab, transform.position,
            Quaternion.identity); // create shard animation prefab at current location
        shard.GetComponent<SkillObject_Shard>().SetupShard(detonationTime); // do explosion 
        
    }
}