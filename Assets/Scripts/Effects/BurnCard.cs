using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class BurnCard : MonoBehaviour
{
    private static readonly int DissolveId = Shader.PropertyToID("_Dissolve");
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");
    
    [SerializeField] float duration = 1f;
    [SerializeField] private bool destroyOnFinish = false;
    
    public Material burnMat;

    [SerializeField] private Image img;
    [SerializeField] private Material mat;
    private int textureId = -1;
    private Coroutine routine;

    public bool IsPlaying => routine != null;
    
    private void Awake()
    {
        mat = new Material(burnMat);
        img = GetComponent<Image>();
        mat.SetFloat(DissolveId, 0f);
        img.material = mat;
        
        textureId = FindTextureProperty(mat);
        if (textureId == -1)
            Debug.LogError("BurnCard: the burn shader has no visible texture property.", this);
 
        // Cards get their sprite later (CardTierSprite), so it may not exist yet.
        if (img.sprite != null) SetTexture(img.sprite.texture);
    }
    
    public void Burn(Action onFinsihed = null)
    {
        //burnMat.SetTexture("_mainTex", img.sprite.texture);
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(BurnRoutine(onFinsihed));
    }

    public void SetTexture(Texture texture)
    {
        if (mat == null || textureId == -1 || texture == null) return;
        mat.SetTexture(textureId, texture);
    }
    
    private static int FindTextureProperty(Material m)
    {
        if (m.HasProperty(MainTexId)) return MainTexId;
 
        Shader s = m.shader;
        for (int i = 0; i < s.GetPropertyCount(); i++)
        {
            bool isTexture = s.GetPropertyType(i) == ShaderPropertyType.Texture;
            bool hidden = (s.GetPropertyFlags(i) & ShaderPropertyFlags.HideInInspector) != 0;
            if (isTexture && !hidden) return s.GetPropertyNameId(i);
        }
        return -1;
    }
    
    IEnumerator BurnRoutine(Action onFinished)
    {
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            mat.SetFloat(DissolveId, t / duration);
            yield return null;
        }
        
        routine = null;

        if (destroyOnFinish)
        {
            mat.SetFloat(DissolveId, 1f);
            onFinished?.Invoke();
            Destroy(gameObject);
        }
        else
        {
            mat.SetFloat(DissolveId, 0f);
            onFinished?.Invoke();
        }
        
        mat.SetFloat(DissolveId, 0f);
    }

    private void OnDestroy()
    {
        if (mat != null) Destroy(mat);
    }
}
