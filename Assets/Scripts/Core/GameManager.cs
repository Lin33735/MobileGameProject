using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("System")]
    [SerializeField] private PlayerStats stats;
    [SerializeField] private EnemyManager enemy;
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private BurnCard burnCard;
    [SerializeField] private TapManager tapManager;
    [SerializeField] private UpgradeManager upgrades;

    [Header("UI")]
    [SerializeField] private BarDisplayUI hpBar;
    [SerializeField] private BarDisplayUI timerBarR;
    [SerializeField] private BarDisplayUI timerBarL;
    [SerializeField] private TMP_Text roundCounter;
    [SerializeField] private Image enemyImage;
    [SerializeField] private TMP_Text atkStat;
    [SerializeField] private TMP_Text critRStat;
    [SerializeField] private TMP_Text critDMGStat;
    [SerializeField] private TMP_Text gameOverScore;
    
    
    private void OnEnable()
    {
        enemy.OnSpawn += HandleEnemySpawn;
        enemy.OnHealthChanged += HandleEnemyHealthChange;
        enemy.OnDefeated += HandleEnemyDefeated;
        roundManager.OnRoundStart += HandleRoundStart;
        roundManager.OnTimeChange += HandleTimeChange;
        roundManager.OnRoundFinished += HandleRoundFinished;
        stats.OnStatsChanged += HandleStatsChange;
    }
    
    private void OnDisable()
    {
        enemy.OnSpawn -= HandleEnemySpawn;
        enemy.OnHealthChanged -= HandleEnemyHealthChange;
        enemy.OnDefeated -= HandleEnemyDefeated;
        roundManager.OnRoundStart -= HandleRoundStart;
        roundManager.OnTimeChange -= HandleTimeChange;
        roundManager.OnRoundFinished -= HandleRoundFinished;
        stats.OnStatsChanged -= HandleStatsChange;
    }

    private void Start()
    {
        StartNextRound();
    }

    private void StartNextRound()
    {
        roundManager.StartRound(true);
        enemy.Spawn(roundManager.round);
    }
    
    private void HandleEnemyDefeated(bool isFace, bool isJkr)
    {
        upgrades.RecordDefeat(new CardData(enemy.Value, isFace, isJkr, enemyImage.sprite, enemyImage.color));
        
        tapManager.pauseTaps = true;
        roundManager.AdvanceRound(); 
        roundManager.pauseTimer = true;
        burnCard.Burn(() =>
        {
            int roundsCompleted = roundManager.round - 1;
            if (upgrades.IsUpgradeDue(roundsCompleted)) upgrades.BeginUpgradePhase(StartNextRound);
            else StartNextRound();
            tapManager.pauseTaps = false;
        });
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

    private void HandleRoundFinished(float roundNum)
    {
        roundCounter.text = "Round: " + roundNum;
        gameOverScore.text = "Round: " + roundNum;
    }
    private void HandleStatsChange()
    {
        atkStat.text = "ATK = " + stats.attack;
        critRStat.text = "Crit Rate = " + stats.critRate;
        critDMGStat.text = "Crit DMG = " + stats.critMult;
    }
}