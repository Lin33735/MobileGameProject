using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class UpgradeCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private TMP_Text valueLabel;
    [SerializeField] private Image portrait;
    [SerializeField] private CardTierSprite tierSprite;
    
    [Header("Drag")]
    [SerializeField, Range(0.2f, 1f)] private float dragScale = 0.6f;
    [SerializeField] private float shrinkDuration = 0.12f;
    [SerializeField] private float returnDuration = 0.25f;
    
    [SerializeField] private float destroyDelay = 1.2f;
    
    public CardData Data { get; private set; }
    public bool Consumed { get; private set; }
    
    private CanvasGroup group;
    private RectTransform rect;
    private RectTransform dragLayer;
    private Canvas rootCanvas;
    private Vector3 restScale;
    
    private Transform homeParent;
    private RectTransform placeholder;
    private Coroutine motion;
    
    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        rect = (RectTransform)transform;
        restScale = rect.localScale;
 
        if (valueLabel == null) Debug.LogError("UpgradeCard: Value Label isn't assigned on the prefab.", this);
        if (portrait == null) Debug.LogError("UpgradeCard: Portrait isn't assigned on the prefab.", this);
    }
    
    public void Setup(CardData data, RectTransform layer)
    {
        Data = data;
        dragLayer = layer;
        
        valueLabel.text = data.Value.ToString();
        //portrait.sprite = data.Portrait;
        portrait.color = data.Tint;
        if (TryGetComponent(out CardTierSprite tierSprite)) tierSprite.Apply(data.Value);
    }
    
    public void Consume()
    {
        if (Consumed) return;
        Consumed = true;
        group.blocksRaycasts = false;
        
        ReleaseSlot(); // the tray closes the gap
 
        BurnCard burn = GetComponentInChildren<BurnCard>();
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
        CreateSlot();
 
        transform.SetParent(dragLayer, true); // out of the layout group, and drawn on top
        transform.SetAsLastSibling();
 
        group.blocksRaycasts = false; // so the drop zone underneath receives the drop
        StartMotion(ShrinkTo(dragScale));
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
 
        StartMotion(ReturnToTray());
    }
    
    private void CreateSlot()
    {
        homeParent = transform.parent;
 
        GameObject slot = new GameObject("CardSlot", typeof(RectTransform), typeof(LayoutElement));
        placeholder = (RectTransform)slot.transform;
        placeholder.SetParent(homeParent, false);
        placeholder.SetSiblingIndex(transform.GetSiblingIndex());
 
        Vector2 size = rect.rect.size;
        placeholder.sizeDelta = size;
 
        LayoutElement element = slot.GetComponent<LayoutElement>();
        element.preferredWidth = size.x;
        element.preferredHeight = size.y;
    }
    
    private void ReleaseSlot()
    {
        if (placeholder == null) return;
 
        placeholder.gameObject.SetActive(false); // drops out of the layout right away
        Destroy(placeholder.gameObject);
        placeholder = null;
    }
    
    private void OnDestroy() => ReleaseSlot();
    
    private void StartMotion(IEnumerator routine)
    {
        if (motion != null) StopCoroutine(motion);
        motion = StartCoroutine(routine);
    }
    
    private IEnumerator ShrinkTo(float factor)
    {
        Vector3 from = rect.localScale;
        Vector3 to = restScale * factor;
 
        for (float t = 0f; t < shrinkDuration; t += Time.unscaledDeltaTime)
        {
            rect.localScale = Vector3.Lerp(from, to, EaseOut(t / shrinkDuration));
            yield return null;
        }
 
        rect.localScale = to;
        motion = null;
    }
    
    private IEnumerator ReturnToTray()
    {
        Vector3 startPos = rect.position;
        Vector3 startScale = rect.localScale;
 
        for (float t = 0f; t < returnDuration; t += Time.unscaledDeltaTime)
        {
            if (placeholder == null) yield break; // the slot was removed, e.g. the tray was cleared
 
            float k = EaseOut(t / returnDuration);
            rect.position = Vector3.Lerp(startPos, placeholder.position, k);
            rect.localScale = Vector3.Lerp(startScale, restScale, k);
            yield return null;
        }
 
        // Slide back into the layout group, in the placeholder's place.
        int index = placeholder != null ? placeholder.GetSiblingIndex() : homeParent.childCount;
        ReleaseSlot();
 
        transform.SetParent(homeParent, true);
        transform.SetSiblingIndex(index);
        rect.localScale = restScale;
 
        group.blocksRaycasts = true;
        motion = null;
    }
    
    private static float EaseOut(float u)
    {
        return 1f - Mathf.Pow(1f - Mathf.Clamp01(u), 3f);
    }
}
