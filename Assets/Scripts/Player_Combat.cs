using UnityEngine;

public class Player_Combat : Entity_Combat
{
    [Header("Counter attack details")] [SerializeField]
    private float counterRecovery = 0.1f; // time gap for next counter attack if tried before 

    public bool CounterAttackPerformed()
    {
        var hasPerformedCounter = false;

        // loop through attacked enemy list to counter-attack if possible
        foreach (var targete in GetDetectedColliders())
        {
            var counterable = targete.GetComponent<ICounterable>();
            if (counterable == null) continue; // nothing is detected
            if (counterable.CanBeCountered)
            {
                // object is in the counter window, do counter attack
                counterable.HandleCounter();
                hasPerformedCounter = true; // play counterattack animation 
            }
        }

        return hasPerformedCounter; // no counterattack, so no animation need to be performed 
    }

    public float GetCounterRecoveryDuration()
    {
        return counterRecovery;
    }
}