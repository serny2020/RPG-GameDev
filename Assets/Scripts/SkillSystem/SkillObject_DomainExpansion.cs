using UnityEngine;

public class SkillObject_DomainExpansion : SkillObject_Base
{
    private Skill_DomainExpansion domainManager;

    private float expandSpeed = 2;
    private float duration = 5;
    private float slowDownPercent = .9f;

    private Vector3 targetScale;
    private bool isShrinking;


    private void Update()
    {
        HandleScaling();
    }


    // method to set up the properties of the domain instance
    public void SetupDomain(Skill_DomainExpansion domainManager)
    {
        this.domainManager = domainManager;
        var duration = domainManager.GetDomainDuration();
        var maxSize = domainManager.maxDomainSize;
        slowDownPercent = domainManager.GetSlowPercentage();
        expandSpeed = domainManager.expandSpeed;

        targetScale = Vector3.one * maxSize;
        Invoke(nameof(ShrinkDomain), duration); // domain existing time is duration, shrink afterward 
    }


    // method changing size of domain
    private void HandleScaling()
    {
        var sizeDifference = Mathf.Abs(transform.localScale.x - targetScale.x);
        var shouldChangeScale = sizeDifference > .1f; // check if domain size reached target

        // create smooth expansion animation 
        // by using Lerp
        if (shouldChangeScale)
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, expandSpeed * Time.deltaTime);

        // shrinking
        if (isShrinking && sizeDifference < .1f) TerminateDomain();
    }

    // method clear the list of enemies in domain at the end of skills
    private void TerminateDomain()
    {
        domainManager.ClearTargets(); // clear enemies inside domain 
        Destroy(gameObject);
    }

    // method to toggle shrink
    private void ShrinkDomain()
    {
        targetScale = Vector3.zero;
        isShrinking = true;
    }

    // method slowdown enemy if within the domain
    // this method is triggered on collision detection
    private void OnTriggerEnter2D(Collider2D collision)
    {
        var enemy = collision.GetComponent<Enemy>();

        if (enemy == null)
            return;
        domainManager.AddTarget(enemy); // add enemies inside domain to list
        enemy.SlowDownEntity(duration, slowDownPercent, true); // apply slowdown effect on enemy movement
    }

    // reset slowdown if outside domain
    private void OnTriggerExit2D(Collider2D collision)
    {
        var enemy = collision.GetComponent<Enemy>();

        if (enemy == null)
            return;

        enemy.StopSlowDown(); // stop slowdown effect
    }
}