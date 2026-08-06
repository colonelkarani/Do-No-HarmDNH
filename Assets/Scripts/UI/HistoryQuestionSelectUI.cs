using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class HistoryQuestionSelectUI : MonoBehaviour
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

    public void Show(PatientController patient, UIManager manager, MedicalSystem system, List<HistoryQuestionTemplate> questions)
    {
        currentPatient = patient;
        uiManager = manager;

        if (titleText != null)
            titleText.text = FormatEnumName(system.ToString()) + " Questions";

        ClearButtons();

        foreach (HistoryQuestionTemplate question in questions)
        {
            if (question == null) continue;

            HistoryQuestionTemplate capturedQuestion = question;

            GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);

            TextMeshProUGUI label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
                label.text = capturedQuestion.questionText;

            Button btn = buttonObj.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnQuestionChosen(capturedQuestion));
        }

        panelRoot.SetActive(true);
    }

    private void OnQuestionChosen(HistoryQuestionTemplate question)
    {
        Debug.Log($"Asking Patient: {question.questionText}");
        // Trigger patient response dialogue here later!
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