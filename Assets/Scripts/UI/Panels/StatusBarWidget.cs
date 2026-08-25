using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatBarWidget : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI labelText;
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI valueText;

    [Header("Color Thresholds (fraction of range, 0-1, where 1 = healthy)")]
    [SerializeField] private Color goodColor = new Color(0.3f, 0.75f, 0.3f);
    [SerializeField] private Color warningColor = new Color(0.95f, 0.65f, 0.15f);
    [SerializeField] private Color criticalColor = new Color(0.8f, 0.2f, 0.2f);
    [SerializeField] private float warningThreshold = 0.5f;
    [SerializeField] private float criticalThreshold = 0.2f;

    [Header("Delta Popup (optional — leave deltaText unassigned to skip this entirely)")]
    [SerializeField] private TextMeshProUGUI deltaText;
    [SerializeField] private float deltaDisplayDuration = 1.5f;
    private Coroutine deltaRoutine;

    public void SetLabel(string label)
    {
        if (labelText != null) labelText.text = label;
    }

    // healthFraction: 1 = fully healthy, 0 = fully critical, regardless of whether
    // the underlying stat counts up or down — the caller (PlayerStatsPanel) is the
    // only place that needs to know reputation-high-is-good vs burnout-high-is-bad.
    public void SetValue(float displayValue, float healthFraction)
    {
        if (fillImage != null) fillImage.fillAmount = Mathf.Clamp01(healthFraction);
        if (valueText != null) valueText.text = Mathf.RoundToInt(displayValue).ToString();

        Color c = healthFraction <= criticalThreshold ? criticalColor
                : healthFraction <= warningThreshold ? warningColor
                : goodColor;
        if (fillImage != null) fillImage.color = c;
    }

    public void ShowDelta(int delta, bool isGoodChange)
    {
        if (deltaText == null || delta == 0) return;
        if (deltaRoutine != null) StopCoroutine(deltaRoutine);
        deltaRoutine = StartCoroutine(DeltaRoutine(delta, isGoodChange));
    }

    private IEnumerator DeltaRoutine(int delta, bool isGoodChange)
    {
        deltaText.gameObject.SetActive(true);
        deltaText.text = delta > 0 ? $"+{delta}" : delta.ToString();
        deltaText.color = isGoodChange ? goodColor : criticalColor;
        yield return new WaitForSeconds(deltaDisplayDuration);
        deltaText.gameObject.SetActive(false);
        deltaRoutine = null;
    }
}