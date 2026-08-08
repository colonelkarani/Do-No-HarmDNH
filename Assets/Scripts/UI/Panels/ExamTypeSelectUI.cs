using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Text.RegularExpressions;

public class ExamTypeSelectUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TextMeshProUGUI titleText;

    private PatientController currentPatient;
    private UIManager uiManager;
    private MedicalSystem currentSystem;

    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    public void Show(PatientController patient, UIManager manager, MedicalSystem system)
    {
        currentPatient = patient;
        uiManager = manager;
        currentSystem = system;

        if (titleText != null)
            titleText.text = FormatEnumName(system.ToString()) + " — Select Exam Type";

        ClearButtons();

        foreach (ExamType type in Enum.GetValues(typeof(ExamType)))
        {
            ExamType captured = type;

            GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);

            TextMeshProUGUI label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
                label.text = FormatEnumName(captured.ToString());

            Button btn = buttonObj.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnTypeChosen(captured));
        }

        panelRoot.SetActive(true);
    }

    private void OnTypeChosen(ExamType selectedType)
    {
        uiManager.OpenExamSites(currentPatient, currentSystem, selectedType);
    }

    public void Hide()
    {
        currentPatient = null;
        uiManager = null;
        ClearButtons();
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    private void ClearButtons()
    {
        for (int i = buttonContainer.childCount - 1; i >= 0; i--)
            Destroy(buttonContainer.GetChild(i).gameObject);
    }

    private string FormatEnumName(string rawName)
    {
        return Regex.Replace(rawName, "([a-z])([A-Z])", "$1 $2");
    }
}