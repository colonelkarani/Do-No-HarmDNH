using UnityEngine;
using TMPro;

public class ProcessingIndicatorUI : MonoBehaviour
{
    public static ProcessingIndicatorUI Instance { get; private set; }

    [SerializeField] private GameObject indicatorRoot;
    [SerializeField] private RectTransform spinnerIcon;
    [SerializeField] private TextMeshProUGUI processingText;
    [SerializeField] private float spinSpeed = 180f; // degrees per second

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        if (indicatorRoot != null) indicatorRoot.SetActive(false);
    }

    private void Update()
    {
        if (spinnerIcon != null && indicatorRoot.activeSelf)
            spinnerIcon.Rotate(0f, 0f, -spinSpeed * Time.deltaTime);
    }

    public void Show(string message)
    {
        if (processingText != null) processingText.text = message;
        if (indicatorRoot != null) indicatorRoot.SetActive(true);
    }

    public void Hide()
    {
        if (indicatorRoot != null) indicatorRoot.SetActive(false);
    }
}