using TMPro;
using UnityEngine;

public class DmgText : MonoBehaviour
{
    public Color iColor, rColor;
    public Vector3 iPos, fPos;
    public Vector3 startPos;
    public float fadeDur;
    private float fadeStart;

    public TMP_Text text;

    private void Start()
    {
        fadeStart = Time.time;
        startPos = transform.localPosition;
    }

    private void Update()
    {
        float progress = (Time.time - fadeStart) / fadeDur;
        if (progress <= 1)
        {
            transform.localPosition = startPos + Vector3.Lerp(iPos, fPos, progress);
            text.color = Color.Lerp(iColor, rColor, progress);
        }
        else Destroy(gameObject);
    }
}
