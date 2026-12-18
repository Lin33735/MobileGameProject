using System.Collections.Generic;
using UnityEngine;

public class PanelManager : MonoBehaviour
{
    [Tooltip("Leave empty to auto-find every UIPanel under this object (including inactive ones).")]
    [SerializeField] private List<PanelUI> panels = new List<PanelUI>();

    private readonly Dictionary<string, PanelUI> byId = new Dictionary<string, PanelUI>();
    private readonly List<PanelUI> openStack = new List<PanelUI>(); // last = top-most

    /// <summary>True if any panel is open (handy for deciding what a back button should do).</summary>
    public bool AnyOpen
    {
        get
        {
            Prune();
            return openStack.Count > 0;
        }
    }

    private void Awake()
    {
        if (panels.Count == 0) panels.AddRange(GetComponentsInChildren<PanelUI>(true));

        foreach (PanelUI panel in panels)
        {
            panel.Initialize();

            if (byId.ContainsKey(panel.Id))
                Debug.LogWarning($"PanelManager: duplicate panel id \"{panel.Id}\".", panel);
            byId[panel.Id] = panel;

            if (panel.IsOpen) openStack.Add(panel);
        }
    }

    public void PauseGame(bool pause)
    {
        if (pause)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
    }

    // ---- By reference (drag the panel into a button's OnClick) ----

    public void Open(PanelUI panel)
    {
        if (panel == null) return;

        if (panel.closeOthersOnOpen) CloseAllExcept(panel);

        openStack.Remove(panel);
        openStack.Add(panel); // becomes the top-most panel
        panel.Open();
    }

    public void Close(PanelUI panel)
    {
        if (panel == null) return;

        openStack.Remove(panel);
        panel.Close();
    }

    public void Toggle(PanelUI panel)
    {
        if (panel == null) return;

        if (panel.IsOpen) Close(panel);
        else Open(panel);
    }

    // ---- By id (type the panel's id into a button's OnClick, or call from code) ----

    public void Open(string id) => Open(Find(id));
    public void Close(string id) => Close(Find(id));
    public void Toggle(string id) => Toggle(Find(id));

    // ---- Whole-manager actions ----

    /// <summary>Closes the top-most open panel. Wire your back button or Android back key to this.</summary>
    public void Back()
    {
        Prune();
        if (openStack.Count > 0) Close(openStack[openStack.Count - 1]);
    }

    public void CloseAll()
    {
        foreach (PanelUI panel in panels)
            if (panel.IsOpen) Close(panel);
    }

    private void CloseAllExcept(PanelUI keep)
    {
        foreach (PanelUI panel in panels)
            if (panel != keep && panel.IsOpen) Close(panel);
    }

    private PanelUI Find(string id)
    {
        if (byId.TryGetValue(id, out PanelUI panel)) return panel;

        Debug.LogWarning($"PanelManager: no panel with id \"{id}\".", this);
        return null;
    }

    // Drop panels that were closed some other way.
    private void Prune() => openStack.RemoveAll(p => p == null || !p.IsOpen);
}