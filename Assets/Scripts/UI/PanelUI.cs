using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(CanvasGroup))]
public class PanelUI : MonoBehaviour
{
    public enum SlideDirection { None, FromLeft, FromRight, FromTop, FromBottom }
    
    [Header("General")]
    [SerializeField] private string id;
    [SerializeField] private bool startOpen;
    public bool closeOthersOnOpen;
    [SerializeField] private bool deactivateWhenClosed = true;
    [SerializeField] private bool useUnscaledTime = true;
    
    [Header("Fade")]
    [SerializeField] private bool fade = true;
    [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    
    [Header("Slide")]
    [SerializeField] private SlideDirection slideFrom = SlideDirection.None;
    [Tooltip("Distance in canvas units. 0 = slide fully out of the parent.")]
    [SerializeField] private float slideDistance = 0f;
    [SerializeField] private AnimationCurve slideCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    
    [Header("Timing (seconds)")]
    [SerializeField] private float openDuration = 0.3f;
    [SerializeField] private float closeDuration = 0.2f;
    
    [Header("Events")]
    public UnityEvent onOpenStarted = new UnityEvent();
    public UnityEvent onOpened = new UnityEvent();
    public UnityEvent onCloseStarted = new UnityEvent();
    public UnityEvent onClosed = new UnityEvent();
    
    private CanvasGroup group;
    private RectTransform rect;
    private Vector2 shownPos;
    private float progress;   // 0 = closed, 1 = open
    private bool wantsOpen;   // true while open or opening
    private bool initialized;
    private Coroutine routine;
    
    public string Id => string.IsNullOrEmpty(id) ? name : id;
    public bool IsOpen => wantsOpen;
    public bool IsTransitioning => routine != null;
    
    private void Awake() => Initialize();
    
    public void Initialize()
    {
        if (initialized) return;
        initialized = true;
 
        group = GetComponent<CanvasGroup>();
        rect = (RectTransform)transform;
        shownPos = rect.anchoredPosition;
 
        wantsOpen = startOpen;
        progress = startOpen ? 1f : 0f;
        Apply();
        group.interactable = startOpen;
        group.blocksRaycasts = startOpen;
 
        gameObject.SetActive(startOpen || !deactivateWhenClosed);
    }
    
    public void Open() => SetOpen(true);
    public void Close() => SetOpen(false);
    public void Toggle() => SetOpen(!wantsOpen);
 
    private void SetOpen(bool open)
    {
        Initialize();
        if (open == wantsOpen) return;
        wantsOpen = open;
 
        if (open) gameObject.SetActive(true); // must be active to run the coroutine
 
        group.blocksRaycasts = open;
        group.interactable = open;
 
        (open ? onOpenStarted : onCloseStarted).Invoke();
 
        if (routine != null) StopCoroutine(routine);
        routine = null;
 
        if (!isActiveAndEnabled)
        {
            // Can't animate (e.g. a parent is inactive): jump straight to the end state.
            progress = open ? 1f : 0f;
            Apply();
            Finish();
            return;
        }
 
        routine = StartCoroutine(Run());
    }
    
    
    // Animates from wherever it currently is, so interrupting a transition never snaps.
    private IEnumerator Run()
    {
        float goal = wantsOpen ? 1f : 0f;
        float duration = wantsOpen ? openDuration : closeDuration;
 
        while (!Mathf.Approximately(progress, goal))
        {
            float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            progress = duration <= 0f ? goal : Mathf.MoveTowards(progress, goal, dt / duration);
            Apply();
            yield return null;
        }
 
        progress = goal;
        Apply();
        routine = null;
        Finish();
    }
    
    private void Finish()
    {
        if (wantsOpen)
        {
            onOpened.Invoke();
        }
        else
        {
            onClosed.Invoke();
            // A listener might have reopened the panel, so check before turning it off.
            if (!wantsOpen && deactivateWhenClosed) gameObject.SetActive(false);
        }
    }
    
    private void Apply()
    {
        group.alpha = progress <= 0f ? 0f : (fade ? fadeCurve.Evaluate(progress) : 1f);
 
        if (slideFrom == SlideDirection.None)
        {
            rect.anchoredPosition = shownPos;
            return;
        }
 
        Vector2 hiddenPos = shownPos + HiddenOffset();
        rect.anchoredPosition = Vector2.LerpUnclamped(hiddenPos, shownPos, slideCurve.Evaluate(progress));
    }
    
    private Vector2 HiddenOffset()
    {
        Vector2 size = slideDistance > 0f
            ? new Vector2(slideDistance, slideDistance)
            : ParentSize();
 
        switch (slideFrom)
        {
            case SlideDirection.FromLeft:   return new Vector2(-size.x, 0f);
            case SlideDirection.FromRight:  return new Vector2(size.x, 0f);
            case SlideDirection.FromTop:    return new Vector2(0f, size.y);
            case SlideDirection.FromBottom: return new Vector2(0f, -size.y);
            default:                        return Vector2.zero;
        }
    }
    
    private Vector2 ParentSize()
    {
        RectTransform parent = rect.parent as RectTransform;
        return parent != null ? parent.rect.size : rect.rect.size;
    }
 
    // If something deactivates the panel mid-transition, finish the move instead of freezing halfway.
    private void OnDisable()
    {
        if (!initialized || routine == null) return;
        routine = null;
        progress = wantsOpen ? 1f : 0f;
        Apply();
    }
}
