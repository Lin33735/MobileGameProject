using UnityEngine;

public class Shaker : MonoBehaviour
{
    public enum NoiseMode { Smooth, Jitter }
    public enum RetriggerMode { Restart, KeepStrongest, Ignore }

    /// <summary>Multiplies every Shaker in the game. Set to 0 for a "screen shake: off" setting.</summary>
    public static float GlobalIntensity = 1f;

    [Header("Target")]
    [Tooltip("What to shake. Leave empty to shake this object.")]
    [SerializeField] private Transform target;

    [Header("Strength")]
    [Tooltip("Peak offset. UI: canvas units. World objects: world units.")]
    [SerializeField] private float magnitude = 10f;
    [Tooltip("Per-axis multiplier for the position shake. Set an axis to 0 to disable it.")]
    [SerializeField] private Vector3 positionAxes = new Vector3(1f, 1f, 0f);
    [Tooltip("Peak rotation around Z in degrees. 0 = no rotation shake.")]
    [SerializeField] private float rotationDegrees = 0f;

    [Header("Timing")]
    [SerializeField] private float duration = 0.2f;
    [Tooltip("How fast the shake moves, in changes per second.")]
    [SerializeField] private float frequency = 30f;
    [Tooltip("Strength over the shake's lifetime. Left = start, right = end. 1 = full strength.")]
    [SerializeField] private AnimationCurve falloff = AnimationCurve.Linear(0f, 1f, 1f, 0f);
    [Tooltip("On: keeps shaking when Time.timeScale is 0 (e.g. while paused).")]
    [SerializeField] private bool useUnscaledTime = true;

    [Header("Behavior")]
    [Tooltip("Smooth: flowing movement (looks a bit weaker at the same magnitude). Jitter: sharp random snaps.")]
    [SerializeField] private NoiseMode noise = NoiseMode.Smooth;
    [Tooltip("What happens if Shake() is called while already shaking.\n" +
             "Restart: always restart.\n" +
             "KeepStrongest: only restart if the new shake is at least as strong as what's left.\n" +
             "Ignore: let the current shake finish.")]
    [SerializeField] private RetriggerMode retrigger = RetriggerMode.Restart;

    private bool active;
    private float elapsed;
    private float curMagnitude, curRotation, curDuration;
    private float seed;
    private int lastStep;
    private Vector4 jitter;
    private Vector3 appliedOffset;
    private float appliedRot;

    private Transform Target => target != null ? target : transform;

    // ---- Public API ----

    /// <summary>Shake using the settings in the Inspector.</summary>
    public void Shake() => Begin(magnitude, duration, rotationDegrees);

    /// <summary>Shake with the Inspector settings scaled by a multiplier (e.g. 2 for a crit).</summary>
    public void Shake(float intensity) => Begin(magnitude * intensity, duration, rotationDegrees * intensity);

    /// <summary>Shake with a custom magnitude and duration; other settings come from the Inspector.</summary>
    public void Shake(float customMagnitude, float customDuration) => Begin(customMagnitude, customDuration, rotationDegrees);

    /// <summary>Stops immediately and puts the object back where it was.</summary>
    public void Stop()
    {
        Apply(Vector3.zero, 0f);
        active = false;
    }

    // ---- Internals ----

    private void Begin(float mag, float dur, float rot)
    {
        if (dur <= 0f || GlobalIntensity <= 0f) return;

        mag *= GlobalIntensity;
        rot *= GlobalIntensity;

        if (active)
        {
            if (retrigger == RetriggerMode.Ignore) return;
            if (retrigger == RetriggerMode.KeepStrongest && mag < CurrentStrength()) return;
        }

        curMagnitude = mag;
        curRotation = rot;
        curDuration = dur;
        elapsed = 0f;
        seed = Random.value * 1000f;
        lastStep = int.MinValue;
        active = true;
    }

    private float CurrentStrength()
    {
        return curMagnitude * falloff.Evaluate(Mathf.Clamp01(elapsed / curDuration));
    }

    private void LateUpdate()
    {
        if (!active) return;

        elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        float progress = elapsed / curDuration;

        if (progress >= 1f)
        {
            Stop();
            return;
        }

        float strength = falloff.Evaluate(progress);
        Vector4 n = Sample(elapsed);

        Vector3 offset = new Vector3(
            n.x * positionAxes.x,
            n.y * positionAxes.y,
            n.z * positionAxes.z) * (curMagnitude * strength);

        Apply(offset, n.w * curRotation * strength);
    }

    // Returns four values in -1..1: x, y, z for position and w for rotation.
    private Vector4 Sample(float time)
    {
        if (noise == NoiseMode.Smooth)
        {
            float t = time * frequency;
            return new Vector4(
                Mathf.PerlinNoise(seed, t) * 2f - 1f,
                Mathf.PerlinNoise(seed + 17.3f, t) * 2f - 1f,
                Mathf.PerlinNoise(seed + 41.7f, t) * 2f - 1f,
                Mathf.PerlinNoise(seed + 63.1f, t) * 2f - 1f);
        }

        int step = Mathf.FloorToInt(time * frequency);
        if (step != lastStep)
        {
            lastStep = step;
            jitter = new Vector4(
                Random.Range(-1f, 1f), Random.Range(-1f, 1f),
                Random.Range(-1f, 1f), Random.Range(-1f, 1f));
        }
        return jitter;
    }

    // Applies only the change since last frame, so anything else moving this object keeps working.
    private void Apply(Vector3 offset, float rotZ)
    {
        if (offset == appliedOffset && Mathf.Approximately(rotZ, appliedRot)) return;

        Transform t = Target;
        t.localPosition += offset - appliedOffset;
        t.localRotation *= Quaternion.Euler(0f, 0f, rotZ - appliedRot);

        appliedOffset = offset;
        appliedRot = rotZ;
    }

    private void OnDisable() => Stop();
}