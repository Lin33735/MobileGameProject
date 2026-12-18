using System;
using UnityEngine;

public enum StatType { Attack, CritRate, CritMult}

public class PlayerStats : MonoBehaviour
{
    
    [Header("Stats")]
    public float attack = 10f;
    public float critRate;
    public float critMult = 0.5f;

    [Header("Stat Scaling (Per Point)")] 
    public float attackPerPoint = 1f;
    public float critRatePerPoint = 0.02f;
    public float critMultPerPoint = 0.1f;
    
    public float RollDamage()
    {
        int crits = Mathf.FloorToInt(critRate);
        if (UnityEngine.Random.value <= critRate) crits++;
        return attack * (1f + crits * critMult);
    }
    
    public event Action OnStatsChanged;
    
    public void ApplyStats(StatType stat, int value)
    {
        switch (stat)
        {
            case StatType.Attack: attack += value * attackPerPoint; break;
            case StatType.CritRate: critRate += value * critRatePerPoint; break;
            case StatType.CritMult: critMult += value * critMultPerPoint; break;
        }
        OnStatsChanged?.Invoke();
    }
}