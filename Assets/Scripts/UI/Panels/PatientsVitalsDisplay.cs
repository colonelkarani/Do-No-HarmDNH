using TMPro;
using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class PatientVitalsDisplay : MonoBehaviour
{
    [Header("Source")]
    [SerializeField] private PatientVitalsController vitals;

    [Header("Text Fields")]
    [SerializeField] private TextMeshProUGUI heartRateText;
    [SerializeField] private TextMeshProUGUI bloodPressureText;
    [SerializeField] private TextMeshProUGUI spo2Text;
    [SerializeField] private TextMeshProUGUI temperatureText;
    [SerializeField] private TextMeshProUGUI respiratoryRateText;

    [Header("Refresh Rate")]
    [Tooltip("Real monitors refresh numerically ~once a second, not every frame. Prevents jitter-flicker from vitals variance.")]
    [SerializeField] private float refreshInterval = 1.0f;

    [Header("Abnormal Range Flags (visual only — not clinical logic)")]
    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color abnormalColor = Color.red;
    [SerializeField] private Vector2Int normalHeartRateRange = new Vector2Int(60, 100);
    [SerializeField] private Vector2Int normalSystolicRange = new Vector2Int(90, 130);
    [SerializeField] private float normalSpo2Min = 94f;
    [SerializeField] private Vector2 normalTempRange = new Vector2(36.1f, 37.5f);
    [SerializeField] private Vector2Int normalRespRateRange = new Vector2Int(12, 20);

    private float timer;
    private Camera mainCam;

    private void Awake()
    {
        if (vitals == null) vitals = GetComponentInParent<PatientVitalsController>();
        mainCam = Camera.main;
    }

    private void LateUpdate()
    {
        // Billboard — same approach as BillboardIcon, kept local since Canvas needs
        // a slightly different pivot behavior (upright, not full look-rotation).
        if (mainCam != null)
        {
            transform.rotation = Quaternion.LookRotation(transform.position - mainCam.transform.position);
        }

        timer += Time.deltaTime;
        if (timer >= refreshInterval)
        {
            timer = 0f;
            Refresh();
        }
    }

    private void Refresh()
    {
        if (vitals == null) return;

        SetField(heartRateText, $"{vitals.HeartRate}", IsInRange(vitals.HeartRate, normalHeartRateRange));
        SetField(bloodPressureText, $"{vitals.SystolicBP}/{vitals.DiastolicBP}", IsInRange(vitals.SystolicBP, normalSystolicRange));
        SetField(spo2Text, $"{vitals.OxygenSaturation:0}%", vitals.OxygenSaturation >= normalSpo2Min);
        SetField(temperatureText, $"{vitals.Temperature:0.0}°C", vitals.Temperature >= normalTempRange.x && vitals.Temperature <= normalTempRange.y);
        SetField(respiratoryRateText, $"{vitals.RespiratoryRate}", IsInRange(vitals.RespiratoryRate, normalRespRateRange));
    }

    private void SetField(TextMeshProUGUI field, string value, bool isNormal)
    {
        if (field == null) return;
        field.text = value;
        field.color = isNormal ? normalColor : abnormalColor;
    }

    private bool IsInRange(int value, Vector2Int range) => value >= range.x && value <= range.y;
}