using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BurnCard : MonoBehaviour
{
    private static readonly int DissolveId = Shader.PropertyToID("_Dissolve");
    
    
    [SerializeField] float duration = 1f;
    [SerializeField] private bool destroyOnFinish = false;
    
    public Material burnMat;

    [SerializeField] private Image img;
    [SerializeField] private Material mat;
    private Coroutine routine;

    public bool IsPlaying => routine != null;
    
    private void Awake()
    {
        mat = new Material(burnMat);
        img = GetComponent<Image>();
        mat.SetFloat(DissolveId, 0f);
        img.material = mat;
    }
    
    public void Burn(Action onFinsihed = null)
    {
        //burnMat.SetTexture("_mainTex", img.sprite.texture);
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(BurnRoutine(onFinsihed));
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
