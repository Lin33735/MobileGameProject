using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public readonly struct CardData
{
    public readonly int Value;
    public readonly bool IsFace;
    public readonly bool IsJkr;
    public readonly Sprite Sprite;
    public readonly Color Tint;

    public CardData(int value, bool isFace, bool isJkr, Sprite sprite, Color tint)
    {
        Value = value;
        IsFace = isFace;
        IsJkr = isJkr;
        Sprite = sprite;
        Tint = tint;
    }
}

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private int roundsPerUpgrade = 5;
    
    [Header("References")]
    [SerializeField] private PlayerStats stats;
    [SerializeField] private PanelManager panels;
    [SerializeField] private PanelUI upgradePanel;
    [SerializeField] private PanelUI playPanel;
    [SerializeField] private UpgradeCard cardPrefab;

    [SerializeField] private RectTransform cardTray;
    [SerializeField] private RectTransform dragLayer;
    [SerializeField] private float closeDelay = 1.2f;
    
    private readonly List<CardData> pending = new List<CardData>();
    private Action onFinished;
    private int cardsLeft;
    
    public bool IsActive { get; private set; }
    
    public bool IsUpgradeDue(int roundsCompleted)
    {
        return roundsCompleted > 0 && roundsCompleted % roundsPerUpgrade == 0;
    }
    
    public void RecordDefeat(CardData card) => pending.Add(card);
    
    
    public void BeginUpgradePhase(Action onDone)
    {
        Debug.Log($"BeginUpgradePhase with {pending.Count} cards");
        if (pending.Count == 0)
        {
            onDone?.Invoke();
            return;
        }
 
        IsActive = true;
        onFinished = onDone;
        cardsLeft = pending.Count;
 
        foreach (CardData data in pending)
            Instantiate(cardPrefab, cardTray).Setup(data, dragLayer);
 
        pending.Clear();
        panels.Close(playPanel);
        panels.Open(upgradePanel);
    }
    
    public void AssignCard(UpgradeCard card, StatType stat)
    {
        if (!IsActive || card.Consumed) return;
        
        stats.ApplyStats(stat, card.Data.Value);
        card.Consume();
        cardsLeft --;

        if (cardsLeft <= 0) StartCoroutine(FinishPhase());
    }

    private IEnumerator FinishPhase()
    {
        IsActive = false;
        yield return new WaitForSecondsRealtime(closeDelay);
        
        panels.Close(upgradePanel);
        panels.Open(playPanel);
        
        Action done = onFinished;
        onFinished = null;
        done?.Invoke();
    }    
}
