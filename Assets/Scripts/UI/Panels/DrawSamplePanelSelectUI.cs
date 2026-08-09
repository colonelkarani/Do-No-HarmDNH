using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DrawSamplePanelSelectUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TextMeshProUGUI titleText;

    private PatientController currentPatient;
    private PlayerInventory playerInventory;
    private UIManager uiManager;

    private void Awake()
    {
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    public void Show(PatientController patient, PlayerInventory inventory, UIManager manager, LabPanelDatabase database, SampleSourceType source)
    {
        currentPatient = patient;
        playerInventory = inventory;
        uiManager = manager;

        if (titleText != null) titleText.text = $"{source} — Select Test";

        ClearButtons();

        foreach (LabPanelTemplate panel in database.allLabPanels)
        {
            if (panel == null || panel.requiredSampleSource != source) continue;
            SpawnPanelButton(panel);
        }

        panelRoot.SetActive(true);
    }

    private void SpawnPanelButton(LabPanelTemplate panel)
    {
        GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);
        TextMeshProUGUI label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();

        bool alreadyOrdered = PlayerLabOrders.Instance != null && PlayerLabOrders.Instance.WasOrdered(currentPatient, panel);
        if (label != null) label.text = alreadyOrdered ? $"{panel.panelName} (Ordered)" : panel.panelName;

        Button btn = buttonObj.GetComponent<Button>();
        btn.interactable = !alreadyOrdered;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => OnPanelChosen(panel, btn, label));
    }

    private void OnPanelChosen(LabPanelTemplate panel, Button btn, TextMeshProUGUI label)
    {
        bool success = LabSampleCollector.TryCollectSample(currentPatient, panel, playerInventory);
        if (success)
        {
            btn.interactable = false;
            if (label != null) label.text = $"{panel.panelName} (Ordered)";
        }
    }

    public void Hide()
    {
        currentPatient = null;
        playerInventory = null;
        uiManager = null;
        ClearButtons();
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void ClearButtons()
    {
        for (int i = buttonContainer.childCount - 1; i >= 0; i--)
            Destroy(buttonContainer.GetChild(i).gameObject);
    }
}