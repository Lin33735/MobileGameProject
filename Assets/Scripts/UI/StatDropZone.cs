using UnityEngine;
using UnityEngine.EventSystems;

public class StatDropZone : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private StatType stat;
    [SerializeField] private UpgradeManager upgrades;
    [Tooltip("Optional. Shown while a card is hovering over this zone.")]
    [SerializeField] private GameObject highlight;
 
    private void OnEnable() => SetHighlight(false);
 
    public void OnDrop(PointerEventData e)
    {
        SetHighlight(false);
 
        UpgradeCard card = e.pointerDrag != null ? e.pointerDrag.GetComponent<UpgradeCard>() : null;
        if (card != null) upgrades.AssignCard(card, stat);
    }
 
    public void OnPointerEnter(PointerEventData e)
    {
        // pointerDrag is only set while something is being dragged.
        if (e.pointerDrag != null && e.pointerDrag.GetComponent<UpgradeCard>() != null)
            SetHighlight(true);
    }
 
    public void OnPointerExit(PointerEventData e) => SetHighlight(false);
 
    private void SetHighlight(bool on)
    {
        if (highlight != null) highlight.SetActive(on);
    }
}
