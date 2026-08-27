using UnityEngine;
using TMPro;

public interface IProcessingIndicator
{
    void Show(string message);
    void Hide();
}

public class ProcessingIndicatorUI : MonoBehaviour, IProcessingIndicator
{
    [SerializeField] private GameObject indicatorRoot;
    [SerializeField] private RectTransform spinnerIcon;
    [SerializeField] private TextMeshProUGUI processingText;
    [SerializeField] private float spinSpeed = 180f;

    private void Awake()
    {
        if (indicatorRoot != null) indicatorRoot.SetActive(false);
    }

    private void Update()
    {
        if (spinnerIcon != null && indicatorRoot != null && indicatorRoot.activeSelf)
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
