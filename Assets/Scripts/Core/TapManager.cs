using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Random = UnityEngine.Random;

public class TapManager : MonoBehaviour, IPointerDownHandler
{
    [Header("System")]
    [SerializeField] private PlayerStats stats;
    [SerializeField] private EnemyManager enemy;
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private Shaker canvesShaker;
    [SerializeField] private Shaker enemyShaker;
    [SerializeField] private AudioManager audio;
    
    [Header("Effects")]
    [SerializeField] private ParticleSystem hitEffect;
    [SerializeField] private AudioClip hitSound;
    
    [Header("Settings")]
    [SerializeField] private TMP_Text dmgText;
    [SerializeField] private RectTransform dmgTextAnchor; //Where the text appears
    [SerializeField] private Vector2 areaSize = new Vector2(150f, 150f);
    [SerializeField] private RectTransform containter; //the Canvas

    public bool pauseTaps;
    
    public void OnPointerDown(PointerEventData eventData)
    {
        if (pauseTaps) return;
        enemy.TakeDamage(stats.RollDamage());
        Debug.Log(stats.RollDamage());
        roundManager.pauseTimer = false;
        InstantiateDmgText(stats.RollDamage());
        hitEffect.Play();
        audio.PlayAttackSound();
        canvesShaker.Shake();
        enemyShaker.Shake();
    }

    public TMP_Text InstantiateDmgText(float text)
    {
        Vector3 center = containter.InverseTransformPoint(dmgTextAnchor.position);
        
        Vector2 half = areaSize / 2f;
        Vector3 position = center + new Vector3 (Random.Range(-half.x, half.x), Random.Range(-half.y, half.y), 0f);
        position.z = 0f;

        TMP_Text instance = Instantiate(dmgText, containter);
        instance.rectTransform.localPosition = position;
        instance.text = Math.Round(stats.RollDamage(), MidpointRounding.AwayFromZero).ToString();
        return instance;
    }

    private void OnDrawGizmosSelected()
    {
        if (dmgTextAnchor == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(dmgTextAnchor.position, new Vector3(areaSize.x, areaSize.y, 0f));
    }
}
