using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("System")]
    [SerializeField] private PlayerStats stats;
    [SerializeField] private EnemyManager enemy;
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private BurnCard burnCard;
    [SerializeField] private TapManager tapManager;

    [Header("UI")]
    [SerializeField] private BarDisplayUI hpBar;
    [SerializeField] private BarDisplayUI timerBarR;
    [SerializeField] private BarDisplayUI timerBarL;
    
    [SerializeField] private int elitePoints = 3;
    [SerializeField] private int normalPoints = 1;

    private void OnEnable()
    {
        enemy.OnSpawn += HandleEnemySpawn;
        enemy.OnHealthChanged += HandleEnemyHealthChange;
        enemy.OnDefeated += HandleEnemyDefeated;
        roundManager.OnRoundStart += HandleRoundStart;
        roundManager.OnTimeChange += HandleTimeChange;
    }

    private void OnDisable()
    {
        enemy.OnSpawn -= HandleEnemySpawn;
        enemy.OnHealthChanged -= HandleEnemyHealthChange;
        enemy.OnDefeated -= HandleEnemyDefeated;
        roundManager.OnRoundStart -= HandleRoundStart;
        roundManager.OnTimeChange -= HandleTimeChange;
    }

    private void Start()
    {
        StartNextRound();
    }

    private void StartNextRound()
    {
        roundManager.StartRound(waitForFirstHit: roundManager.round >= 0);
        enemy.Spawn(roundManager.round);
    }
    
    private void HandleEnemyDefeated(bool wasElite)
    {
        stats.AddStatPoints(wasElite? elitePoints : normalPoints);
        burnCard.Burn();
        
        roundManager.AdvanceRound();
        if (!roundManager.isFinished) StartNextRound();
        roundManager.pauseTimer = true;
    }
    
    //UI Updates
    private void HandleEnemySpawn(float hp) => hpBar.Init(hp);
    private void HandleEnemyHealthChange(float hp) => hpBar.SetValue(hp);

    private void HandleRoundStart(float time)
    {
        timerBarL.Init(time); 
        timerBarR.Init(time);
    }
    private void HandleTimeChange(float time)
    {
        timerBarL.SetValue(time);
        timerBarR.SetValue(time);
    }
}