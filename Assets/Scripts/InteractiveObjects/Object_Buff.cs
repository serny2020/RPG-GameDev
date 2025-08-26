using System;
using System.Collections;
using UnityEngine;


// encapulation of buff info
[Serializable]
public class Buff
{
    public StatType type;
    public float value;
}

public class Object_Buff : MonoBehaviour
{
    [Header("Buff details")]
    // [SerializeField] private StatType buffType;
    // [SerializeField] private float buffValue = 5;
    [SerializeField]
    private Buff[] buffs; // storing different buffs

    [SerializeField] private float buffDuration = 4;

    [SerializeField] private bool canBeUsed = true;
    [SerializeField] private string buffName;

    [Header("Floaty movement")] [SerializeField]
    private float floatSpeed = 1f; // moving speed

    [SerializeField] private float floatRange = .1f; // moving range
    private SpriteRenderer spriteRenderer; // to get the buff render component, set it transparent after collision 
    private Vector3 startPosition; // used for oscillating effect
    private Entity_Stats statsToModify;

    private void Awake()
    {
        startPosition = transform.position;
        statsToModify = GetComponent<Entity_Stats>();
        spriteRenderer =
            GetComponentInChildren<SpriteRenderer>(); // get the render component for setting its color to transparent 
    }


    private void Update()
    {
        var yOffset = Mathf.Sin(Time.time * floatSpeed) * floatRange; // floating up and down
        transform.position = startPosition + new Vector3(0, yOffset);
    }

    // invoke when player collide with the current object
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (canBeUsed == false) return;
        statsToModify = collision.gameObject.GetComponent<Entity_Stats>();
        StartCoroutine(BuffCo(buffDuration)); // picking up the object with some time
    }

    private IEnumerator BuffCo(float duration)
    {
        canBeUsed = true; // only allowed for picking up once
        spriteRenderer.color = Color.clear; // set is transparent 
        // statsToModify.offense.damage.AddModifier(buffValue, buffName); // add value from the buff
        // statsToModify.GetStatByType(buffType)
        //     .AddModifier(buffValue, buffName); // improve on previous method, adding different buffs
        ApplyBuff(true);
        yield return
            new WaitForSeconds(duration); // coroutine to simulate the buff time (during which buff value is added up)
        // statsToModify.offense.damage.RemoveModifier(buffName); // add value from the buff
        // statsToModify.GetStatByType(buffType).RemoveModifier(buffName);
        ApplyBuff(false);
        Destroy(gameObject); // remove the game object
    }

    private void ApplyBuff(bool apply)
    {
        foreach (var buff in buffs)
            if (apply)
                statsToModify.GetStatByType(buff.type).AddModifier(buff.value, buffName);
            else
                statsToModify.GetStatByType(buff.type).RemoveModifier(buffName);
    }
}