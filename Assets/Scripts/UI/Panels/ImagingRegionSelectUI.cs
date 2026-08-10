using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Text.RegularExpressions;

public class ImagingRegionSelectUI : MonoBehaviour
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

    public void Show(PatientController patient, UIManager manager)
    {
        currentPatient = patient;
        uiManager = manager;

        if (titleText != null) titleText.text = "Select Body Region";

        ClearButtons();

        foreach (BodyRegion region in Enum.GetValues(typeof(BodyRegion)))
        {
            BodyRegion captured = region;
            GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);
            TextMeshProUGUI label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null) label.text = FormatEnumName(captured.ToString());

            Button btn = buttonObj.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => uiManager.OpenImagingRequestSelect(currentPatient, captured));
        }

        panelRoot.SetActive(true);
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

    private string FormatEnumName(string rawName) => Regex.Replace(rawName, "([a-z])([A-Z])", "$1 $2");
}