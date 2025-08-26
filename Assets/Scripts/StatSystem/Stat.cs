using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Stat
{
    [SerializeField] private float baseValue;
    [SerializeField] private List<StatModifier> modifiers = new(); // store the stat objects
    private float finalValue; // final stat value 
    private bool needToBeRecalculated = true; // intial to true (default is false)

    public float GetValue()
    {
        if (needToBeRecalculated)
        {
            finalValue = GetFinalValue();
            needToBeRecalculated = false;
        }

        return finalValue; // return the sum
    }

    public void AddModifier(float value, string source)
    {
        var modToAdd = new StatModifier(value, source); // create new mod class storing stat property 
        modifiers.Add(modToAdd);
        needToBeRecalculated = true; // flag indicating an update of final mod value is required 
    }

    // remove all object with the same source name 
    public void RemoveModifier(string source)
    {
        modifiers.RemoveAll(mod => mod.source == source);
        needToBeRecalculated = true;
    }

    // calculate the final value summing up all mods
    private float GetFinalValue()
    {
        var finalValue = baseValue;
        foreach (var mod in modifiers) finalValue += mod.value;
        return finalValue;
    }

    public void SetBaseValue(float value)
    {
        baseValue = value;
    }

    // class to store source and its corresponding value property
    [Serializable]
    public class StatModifier
    {
        public float value;
        public string source;

        public StatModifier(float value, string source)
        {
            this.value = value;
            this.source = source;
        }
    }
}