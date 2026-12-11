using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BurnCard : MonoBehaviour
{
    [SerializeField] float duration = 1f;
    [SerializeField] public Material burnMat;

    private Image img;
    private Material mat;
    private Coroutine routine;

    public bool IsPlaying => routine != null;
    
    private void Awake()
    {
        img = GetComponent<Image>();
        mat = new Material(burnMat);
        mat.SetFloat("_Dissolve", 0f);
        img.material = mat;
        burnMat.SetTexture("_Texture2D", img.sprite.texture);
    }

    public void Burn()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(BurnRoutine());
    }

    IEnumerator BurnRoutine()
    {
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            mat.SetFloat("_Dissolve", t / duration);
            yield return null;
        }
        
        routine = null;
        
        mat.SetFloat("_Dissolve", 0f);
    }

    private void OnDestroy()
    {
        if (mat != null) Destroy(mat);
    }
}
