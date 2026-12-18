using System;
using Unity.VisualScripting;
using UnityEngine;

public class RoundManager : MonoBehaviour
{
    public event Action<float> OnRoundStart;
    public event Action<float> OnTimeChange;
    public event Action<float> OnRoundFinished;

    [SerializeField] private PanelManager panels;
    [SerializeField] private PanelUI GameOver;
    [SerializeField] private PanelUI GameWin;
    
    [SerializeField] private int maxRound = 25;
    [SerializeField] private float timeRemaining;
    [SerializeField] private bool endless;

    public int round = 1;
    public float timePerRound = 30;
    public bool pauseTimer;
    
    private void Update()
    {
        if (endless || pauseTimer) return;
        
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0)
        {
            timeRemaining = 0f;
            End();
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
        OnRoundFinished?.Invoke(round);
    }

    private void End()
    {
        if (round <= maxRound)
        {
            panels.Open(GameOver);
        }
        if (round >= maxRound)
        {
            panels.Open(GameWin);
        }
    }
}
