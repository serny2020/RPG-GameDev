using UnityEngine;

public class Enemy_Old : MonoBehaviour
{
    [SerializeField] private float redColorDuration = 1; // damage duration

    // variables to keep track of the time passed
    public float currentTimeInGame;

    public float lastTimeWasDamaged;
    private SpriteRenderer spriteRenderer; // get the component 

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        ChangeColorIfNeeded();
    }

    // method that display damage
    private void ChangeColorIfNeeded()
    {
        currentTimeInGame = Time.time;
        if (currentTimeInGame > lastTimeWasDamaged + redColorDuration)
            if (spriteRenderer.color != Color.white)
                spriteRenderer.color = Color.white;
    }

    // callback function to perform the damage
    public void TakeDamage()
    {
        spriteRenderer.color = Color.red;
        lastTimeWasDamaged = Time.time;
    }
}