using System;
using UnityEngine;
using UnityEngine.UI;

public class EnemyManager : MonoBehaviour
{
    public event Action<float> OnSpawn;
    public event Action<float>  OnHealthChanged; 
    public event Action<bool> OnDefeated;
    
    [SerializeField] private Image sprite;
    [SerializeField] private float baseHp = 100f;
    [SerializeField, Range(0f, 1f)] private float hpScaling = 0.1f;
    [SerializeField, Range(0f, 1f)] private float eliteChance = 0.2f;
    [SerializeField] private int roundEliteStarts = 5;
    [SerializeField] private bool isElite = false;
    [SerializeField] private float currentHp;
    
    private bool defeated;
    public bool IsDefeated => defeated;
    
    public void Spawn(int round)
    {
        defeated = false;
        
        if (round == 1)
        {
            currentHp = baseHp;
        }
        else
        {
            isElite = round >= roundEliteStarts && UnityEngine.Random.value <= eliteChance;
            baseHp = (1 + hpScaling) * baseHp;
            currentHp = baseHp * (isElite ? 1.5f : 1f);
        }
        OnSpawn?.Invoke(currentHp);
    }

    public void TakeDamage(float damage)    
    {
        currentHp = Mathf.Max(0f, currentHp - damage);
        OnHealthChanged?.Invoke(currentHp);

        if (currentHp <= 0f)
        {
            defeated = true;
            OnDefeated?.Invoke(isElite);
        }
    }
}