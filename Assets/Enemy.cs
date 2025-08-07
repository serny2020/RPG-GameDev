using UnityEngine;

public class Enemy : MonoBehaviour
{
    // respond with console message
    public void TakeDamage()
    {
        Debug.Log(gameObject.name + " took some damages!");
    }
}