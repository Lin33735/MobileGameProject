using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class UpgradeCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private TMP_Text valueLabel;
    [SerializeField] private Image portrait;
    [SerializeField] private float destroyDelay = 1.2f;
    
    public CardData Data { get; private set; }
    public bool Consumed { get; private set; }
    
    private CanvasGroup group;
    private RectTransform rect;
    private RectTransform dragLayer;
    private Canvas rootCanvas;
    private Transform homeParent;
    private int homeIndex;
    
    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        rect = (RectTransform)transform;
    }
    
    public void Setup(CardData data, RectTransform layer)
    {
        Data = data;
        dragLayer = layer;
 
        valueLabel.text = data.Value.ToString();
        //portrait.sprite = data.Portrait;
        portrait.color = data.Tint;
    }
    
    public void Consume()
    {
        if (Consumed) return;
        Consumed = true;
        group.blocksRaycasts = false;
 
        BurnCard burn = GetComponent<BurnCard>();
        if (burn != null)
        {
            burn.Burn(); // dissolves, calls onGone, then destroys the card
        }
        Destroy(gameObject, burn != null ? destroyDelay : 0f);
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (Consumed) return;
 
        rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
        homeParent = transform.parent;
        homeIndex = transform.GetSiblingIndex();
 
        transform.SetParent(dragLayer, true); // out of the layout group, and drawn on top
        transform.SetAsLastSibling();
 
        group.blocksRaycasts = false; // so the drop zone underneath receives the drop
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (Consumed) return;
        rect.anchoredPosition += eventData.delta / rootCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // A successful drop has already consumed the card: leave it where it landed to burn.
        if (Consumed) return;
 
        group.blocksRaycasts = true;
        transform.SetParent(homeParent, false);
        transform.SetSiblingIndex(homeIndex);
    }
}
