using UnityEngine;

public class SkillObject_TimeEcho : SkillObject_Base
{
    [SerializeField] private GameObject onDeathVfx; // play death vfx
    [SerializeField] private LayerMask whatIsGround; // used to avoid object horizontal sliding 
    private Skill_TimeEcho echoManager;

    public void SetupEcho(Skill_TimeEcho echoManager)
    {
        this.echoManager = echoManager;

        Invoke(nameof(HandleDeath), echoManager.GetTimeEchoDuration()); // 
    }

    private void Update()
    {
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    // stop horizontal movement if object is standing on the ground to prevent sliding 
    private void StopHorizontalMovement()
    {
        var hit = Physics2D.Raycast(transform.position, Vector2.down, 1.5f, whatIsGround);
        if (hit.collider != null)
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    // method plays shadow cloud vfx and destroy the shadow
    public void HandleDeath()
    {
        Instantiate(onDeathVfx, transform.position, Quaternion.identity); // display shadow cloud vfx
        Destroy(gameObject); // destroy the shadow
    }
}