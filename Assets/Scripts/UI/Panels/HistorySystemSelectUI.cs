using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public class HistorySystemSelectUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TextMeshProUGUI titleText;

    private PatientController currentPatient;
    private UIManager uiManager;

    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    public void Show(PatientController patient, UIManager manager)
    {
        currentPatient = patient;
        uiManager = manager;

        if (titleText != null)
            titleText.text = "Select Medical System";

        ClearButtons();

        // Loop through every value in your MedicalSystem enum
        foreach (MedicalSystem system in Enum.GetValues(typeof(MedicalSystem)))
        {
            MedicalSystem capturedSystem = system;

            GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);

            TextMeshProUGUI label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
                label.text = FormatEnumName(capturedSystem.ToString());

            Button btn = buttonObj.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnSystemChosen(capturedSystem));

            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(uiManager.historySystemSelectPanel.GetComponent<RectTransform>());
        }

        panelRoot.SetActive(true);
    }

private void OnSystemChosen(MedicalSystem selectedSystem)
{
    List<HistoryQuestionTemplate> questions = uiManager.globalHistoryDatabase.GetQuestionsBySystem(selectedSystem);
    Debug.Log($"[ROS] {selectedSystem} → {questions.Count} questions found");
    string title = $"Review of Systems — {FormatEnumName(selectedSystem.ToString())}";
    uiManager.OpenHistoryQuestionList(currentPatient, title, questions);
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

    // Turns "RenalUrological" into "Renal Urological" for clean UI display
    private string FormatEnumName(string rawName)
    {
        return Regex.Replace(rawName, "([a-z])([A-Z])", "$1 $2");
    }
}