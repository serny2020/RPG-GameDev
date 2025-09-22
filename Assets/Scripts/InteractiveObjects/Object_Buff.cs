using System;
using System.Collections;
using UnityEngine;


public class Object_Buff : MonoBehaviour
{
    [Header("Buff details")]
    // [SerializeField] private StatType buffType;
    // [SerializeField] private float buffValue = 5;
    [SerializeField]
    private BuffEffectData[] buff; // storing buff of multiple modifiers 

    [SerializeField] private float buffDuration = 4;

    // [SerializeField] private bool canBeUsed = true;
    // private SpriteRenderer spriteRenderer; // to get the buff render component, set it transparent after collision 

    [SerializeField] private string buffName;

    [Header("Floaty movement")] [SerializeField]
    private float floatSpeed = 1f; // moving speed

    [SerializeField] private float floatRange = .1f; // moving range

    private Vector3 startPosition; // used for oscillating effect

    // private Entity_Stats statsToModify;
    private Player_Stats statsToModify; // applying coroutine to buff

    private void Awake()
    {
        startPosition = transform.position;
        // statsToModify = GetComponent<Entity_Stats>();
        // statsToModify = GetComponent<Player_Stats>();
        // spriteRenderer =
        // GetComponentInChildren<SpriteRenderer>(); // get the render component for setting its color to transparent 
    }


    private void Update()
    {
        var yOffset = Mathf.Sin(Time.time * floatSpeed) * floatRange; // floating up and down
        transform.position = startPosition + new Vector3(0, yOffset);
    }

    // invoke when player collide with the current object
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // if (canBeUsed == false) return;
        // statsToModify = collision.gameObject.GetComponent<Entity_Stats>();
        statsToModify = collision.gameObject.GetComponent<Player_Stats>();
        // StartCoroutine(BuffCo(buffDuration)); // picking up the object with some time
        // use CanApplyBuffOf check to constrain use of multiple buffs in one row
        if (statsToModify.CanApplyBuffOf(buffName))
        {
            // modify on coroutine of buff: same type of buff can be applied only once in a row (use set to check)
            // buff is a buff with multiple modifiers 
            statsToModify.ApplyBuff(buff, buffDuration, buffName);
            Destroy(gameObject);
        }
    }

    // private IEnumerator BuffCo(float duration)
    // {
    //     canBeUsed = true; // only allowed for picking up once
    //     spriteRenderer.color = Color.clear; // set is transparent 
    //     // statsToModify.offense.damage.AddModifier(buffValue, buffName); // add value from the buff
    //     // statsToModify.GetStatByType(buffType)
    //     //     .AddModifier(buffValue, buffName); // improve on previous method, adding different buffs
    //     ApplyBuff(true);
    //     yield return
    //         new WaitForSeconds(duration); // coroutine to simulate the buff time (during which buff value is added up)
    //     // statsToModify.offense.damage.RemoveModifier(buffName); // add value from the buff
    //     // statsToModify.GetStatByType(buffType).RemoveModifier(buffName);
    //     ApplyBuff(false);
    //     Destroy(gameObject); // remove the game object
    // }
    //
    // private void ApplyBuff(bool apply)
    // {
    //     foreach (var modifier in buff)
    //         if (apply)
    //             statsToModify.GetStatByType(modifier.type).AddModifier(modifier.value, buffName);
    //         else
    //             statsToModify.GetStatByType(modifier.type).RemoveModifier(buffName);
    // }
}