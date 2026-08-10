using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ImagingRequestSelectUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TextMeshProUGUI titleText;

    private PatientController currentPatient;
    private UIManager uiManager;

    private void Awake()
    {
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    public void Show(PatientController patient, UIManager manager, ImagingRequestDatabase database, ImagingModality modality, BodyRegion region)
    {
        currentPatient = patient;
        uiManager = manager;

        if (titleText != null) titleText.text = $"{FormatEnumName(region.ToString())} — Select Study";

        ClearButtons();

        foreach (ImagingRequestTemplate request in database.allImagingRequests)
        {
            if (request == null || request.modality != modality || request.bodyRegion != region) continue;
            SpawnRequestButton(request);
        }

        panelRoot.SetActive(true);
    }

    private void SpawnRequestButton(ImagingRequestTemplate request)
    {
        GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);
        TextMeshProUGUI label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();

        bool alreadyOrdered = PlayerImagingResults.Instance != null && PlayerImagingResults.Instance.WasOrdered(currentPatient, request);
        if (label != null) label.text = alreadyOrdered ? $"{request.requestName} (Ordered)" : request.requestName;

        Button btn = buttonObj.GetComponent<Button>();
        btn.interactable = !alreadyOrdered;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => OnRequestChosen(request, btn, label));
    }

    private void OnRequestChosen(ImagingRequestTemplate request, Button btn, TextMeshProUGUI label)
    {
        ImagingProcessor.Instance?.StartImaging(currentPatient, request);
        btn.interactable = false;
        if (label != null) label.text = $"{request.requestName} (Processing...)";
    }

    public void Hide()
    {
        currentPatient = null;
        uiManager = null;
        ClearButtons();
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void ClearButtons()
    {
        for (int i = buttonContainer.childCount - 1; i >= 0; i--)
            Destroy(buttonContainer.GetChild(i).gameObject);
    }

    private string FormatEnumName(string rawName) => System.Text.RegularExpressions.Regex.Replace(rawName, "([a-z])([A-Z])", "$1 $2");
}