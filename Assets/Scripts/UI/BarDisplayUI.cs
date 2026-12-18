using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BarDisplayUI : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private Slider bar;
    [SerializeField] private TMP_Text label;
    
    [Header("Label")]
    [SerializeField] private string labelFormat = "{0:0} / {1:0}";
    
    [Header("Animation")]
    [SerializeField] private bool smooth = true;
    [SerializeField] private float smoothSpeed = 8f;
    
    private float max = 1f;
    private float value = 1f;
    private float shown = 1f;

    private float Fraction => value / max;
    
    public void Init(float maxValue)
    {
        max = Mathf.Max(0.0001f, maxValue);
        value = max;
        shown = 1f;
        Refresh();
    }

    public void SetValue(float newValue)
    {
        value = Mathf.Clamp(newValue, 0f, max);
        if (!smooth)
        {
            shown = Fraction;
        }
        Refresh();
    }

    private void Update()
    {
        float target = Fraction;
        if (Mathf.Approximately(shown, target)) return;
            
        shown = Mathf.Lerp(shown, target, 1f - Mathf.Exp(-smoothSpeed * Time.unscaledDeltaTime));
        if (Mathf.Abs(shown - target) > 0.0001f) shown = target;
        
        Applyfill();
    }
    
    private void Refresh()
    {
        Applyfill();
        if (label != null)
        {
            label.text = String.Format(labelFormat, value, max);
        }
    }

    private void Applyfill()
    {
        bar.value = shown;
    }
}
