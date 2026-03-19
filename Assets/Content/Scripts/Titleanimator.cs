using UnityEngine;
using UnityEngine.UI;

public class TitleAnimator : MonoBehaviour
{
    [Header("=== Pop-in au démarrage ===")]
    [Tooltip("Durée de l'animation d'apparition en secondes")]
    public float popInDuration = 0.6f;

    [Tooltip("Scale de départ (0 = invisible, 1.2 = légèrement oversized)")]
    public float popInStartScale = 0f;

    [Tooltip("Scale de rebond (légèrement au-dessus de 1)")]
    public float popInOvershoot = 1.15f;

    [Header("=== Flottement vertical ===")]
    [Tooltip("Amplitude du flottement en pixels")]
    public float bobAmplitude = 18f;

    [Tooltip("Vitesse du flottement (cycles par seconde)")]
    public float bobSpeed = 1.1f;

    [Header("=== Rotation oscillante ===")]
    [Tooltip("Angle max de rotation en degrés")]
    public float tiltAngle = 3.5f;

    [Tooltip("Vitesse de la rotation oscillante")]
    public float tiltSpeed = 0.9f;

    [Header("=== Squish / Stretch ===")]
    [Tooltip("Intensité du squish (0 = aucun)")]
    public float squishAmount = 0.04f;

    [Tooltip("Vitesse du squish")]
    public float squishSpeed = 1.3f;

    // -------------------------------------------------------
    private RectTransform _rect;
    private Vector2        _startAnchoredPos;
    private Vector3        _baseScale;

    private float _popInTimer   = 0f;
    private bool  _popInDone    = false;
    private float _popInPhase   = 0f; // 0→overshoot, 1→settle

    void Awake()
    {
        _rect             = GetComponent<RectTransform>();
        _startAnchoredPos = _rect.anchoredPosition;
        _baseScale        = _rect.localScale;

        // Démarre invisible pour le pop-in
        _rect.localScale = Vector3.zero;
    }

    void Update()
    {
        if (!_popInDone)
        {
            AnimatePopIn();
            return;
        }

        AnimateIdle();
    }

    // -------------------------------------------------------
    // Pop-in : scale de 0 → overshoot → 1 (easing custom)
    // -------------------------------------------------------
    void AnimatePopIn()
    {
        _popInTimer += Time.deltaTime;
        float t = Mathf.Clamp01(_popInTimer / popInDuration);

        float scale;

        if (t < 0.7f)
        {
            // Phase montée : 0 → overshoot
            float t2 = t / 0.7f;
            scale = Mathf.Lerp(popInStartScale, popInOvershoot, EaseOutBack(t2));
        }
        else
        {
            // Phase retombée : overshoot → 1
            float t2 = (t - 0.7f) / 0.3f;
            scale = Mathf.Lerp(popInOvershoot, 1f, EaseOutQuad(t2));
        }

        _rect.localScale = _baseScale * scale;

        if (t >= 1f)
        {
            _rect.localScale = _baseScale;
            _popInDone = true;
        }
    }

    // -------------------------------------------------------
    // Idle : bob + tilt + squish en continu
    // -------------------------------------------------------
    void AnimateIdle()
    {
        float time = Time.time;

        // --- Flottement vertical ---
        float bobOffset = Mathf.Sin(time * bobSpeed * Mathf.PI * 2f) * bobAmplitude;
        _rect.anchoredPosition = _startAnchoredPos + new Vector2(0f, bobOffset);

        // --- Rotation oscillante (légèrement déphasée du bob) ---
        float tilt = Mathf.Sin(time * tiltSpeed * Mathf.PI * 2f + 0.5f) * tiltAngle;
        _rect.localEulerAngles = new Vector3(0f, 0f, tilt);

        // --- Squish / Stretch (perpendiculaire au bob) ---
        float squish = Mathf.Sin(time * squishSpeed * Mathf.PI * 2f) * squishAmount;
        _rect.localScale = new Vector3(
            _baseScale.x * (1f - squish),
            _baseScale.y * (1f + squish),
            _baseScale.z
        );
    }

    // -------------------------------------------------------
    // Easings
    // -------------------------------------------------------
    static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }

    static float EaseOutQuad(float t)
    {
        return 1f - (1f - t) * (1f - t);
    }
}