using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
 
/// <summary>
/// Sets an Image's sprite from a card value. Works on any card: the upgrade card prefab,
/// the main card on the play panel, or anything else that shows a value.
/// Call Apply(value) whenever the card's value is set.
/// </summary>
public class CardTierSprite : MonoBehaviour
{
    [Serializable]
    public class ValueSprite
    {
        [FormerlySerializedAs("minValue")] public int value;
        public Sprite sprite;
    }
 
    [Tooltip("The Image to change. Leave empty to use the Image on this object.")]
    [SerializeField] private Image target;
 
    [FormerlySerializedAs("tiers")]
    [SerializeField] private ValueSprite[] sprites;
 
    [Tooltip("Used when a value has no entry. Leave empty to keep the current sprite.")]
    [SerializeField] private Sprite fallback;
 
    private Dictionary<int, Sprite> lookup;
 
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");

    public void Apply(int value)
    {
        if (target == null) target = GetComponent<Image>();
        if (lookup == null) BuildLookup();

        if (lookup.TryGetValue(value, out Sprite sprite)) target.sprite = sprite;
        else if (fallback != null) target.sprite = fallback;
        else Debug.LogWarning($"CardTierSprite: no sprite set for value {value}.", this);

        // The burn shader ignores the Image's sprite, so give it the texture directly.
        // The default-material check keeps this from touching Unity's shared UI material.
        Material mat = target.material;
        if (target.sprite != null && mat != target.defaultMaterial && mat.HasProperty(MainTexId))
            mat.SetTexture(MainTexId, target.sprite.texture);
    }
 
    private void BuildLookup()
    {
        lookup = new Dictionary<int, Sprite>();
        if (sprites == null) return;
 
        foreach (ValueSprite entry in sprites)
        {
            if (entry.sprite == null) continue;
 
            if (lookup.ContainsKey(entry.value))
                Debug.LogWarning($"CardTierSprite: value {entry.value} is listed more than once.", this);
 
            lookup[entry.value] = entry.sprite;
        }
    }
}