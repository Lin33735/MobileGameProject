using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int statPoints;

    public float attack = 10f;
    public float attackMult = 1f;
    public float critRate;
    public float critMult = 0.5f;
    
    public void AddStatPoints(int amount)
    {
        statPoints += amount;
    }

    public float RollDamage()
    {
        int crits = Mathf.FloorToInt(critRate);
        if (UnityEngine.Random.value <= critRate) crits++;
        return attack * (1f + crits * critMult) * attackMult;
    }

    public bool SpendPoint()
    {
        if (statPoints <= 0) return false;
        statPoints -= 1;
        return true;
    }
}