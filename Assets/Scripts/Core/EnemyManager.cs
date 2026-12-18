using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class EnemyManager : MonoBehaviour
{
    public event Action<float> OnSpawn;
    public event Action<float>  OnHealthChanged; 
    public event Action<bool, bool> OnDefeated;
    
    [SerializeField] private TMP_Text label;
    [SerializeField] private float baseHp = 100f;
    [SerializeField, Range(0f, 1f)] private float hpScaling = 0.1f;
    [SerializeField] private bool isFace = false;
    [SerializeField] private bool isJkr = false;
    [SerializeField] private float currentHp;
    
    [Header("CardValue")]
    [SerializeField] private int minValue = 1;
    [SerializeField] private int maxValue = 14;
    public int suit = 1;
    public int Value { get; private set; }
    public Image sprite;
    
    public void Spawn(int round)
    {
        Value = Random.Range(minValue, maxValue);
        switch (Value)
        {
            case >= 11 when Value != 14:
                isFace = true;
                break;
            case 14:
                isJkr = true;
                break;
        }
        baseHp = (1 + hpScaling) * baseHp;
        currentHp = baseHp * (isFace ? 1.5f : 1f) * (isJkr ? 2f : 1f);
        currentHp = round == 1 ? baseHp : baseHp * (isJkr ? 1.5f : 1f);
        suit = Random.Range(1, 4);
        
        OnSpawn?.Invoke(currentHp);
    }

    public void TakeDamage(float damage)    
    {
        currentHp = Mathf.Max(0f, currentHp - damage);
        OnHealthChanged?.Invoke(currentHp);

        if (currentHp <= 0f)
        {
            OnDefeated?.Invoke(isFace, isJkr);
        }
    }
}