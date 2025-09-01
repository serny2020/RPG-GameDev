using UnityEngine;

public class SkillObject_Shard : SkillObject_Base
{
    [SerializeField] private GameObject vfxPrefab;


    // trigger damage if there is collision detected from enemy 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() == null) return; // skip object if it is not enemy 
        Explode(); // do damage
    }

    public void SetupShard(float detonationTime)
    {
        // calling explosion with delay
        Invoke(nameof(Explode), detonationTime);
    }

    private void Explode()
    {
        DamageEnemiesInRadius(transform, checkRadius); // reducing health point of enemy
        Instantiate(vfxPrefab, transform.position, Quaternion.identity); // play explosion prefab animation 
        Destroy(gameObject); // destroy the shard prefab instance when explosion,
                             // gameObject is current instance that script is running on. 
                             // Destroying prefab data is prohibited  
    }
}