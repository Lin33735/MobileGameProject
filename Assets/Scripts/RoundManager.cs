using System;
using UnityEngine;

public class RoundManager : MonoBehaviour
{
    public event Action<float> OnRoundStart;
    public event Action<float> OnTimeChange;
    
    [SerializeField] private int maxRound = 25;
    [SerializeField] private float timeRemaining;
    [SerializeField] private bool endless;

    public int round = 0;
    public float timePerRound = 30;
    public bool pauseTimer;
    public bool isFinished;
    
    private void Update()
    {
        if (isFinished || endless || pauseTimer) return;
        
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0)
        {
            timeRemaining = 0f;
            OnTimeChange?.Invoke(timeRemaining);
        }
        OnTimeChange?.Invoke(timeRemaining);
    }
    
    public void StartRound(bool waitForFirstHit)
    {
        timeRemaining = timePerRound;
        pauseTimer = waitForFirstHit;
        OnRoundStart?.Invoke(timeRemaining);
    }
    
    public void SetTimerPause(bool paused) => pauseTimer = paused;
    
    public void AdvanceRound()
    {
        round++;
    }

    private void End()
    {
        if (isFinished && round <= maxRound) return;
        isFinished = true;
    }
}
