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
    [SerializeField] private GameObject answerTextPrefab; // plain TMP text, no button
    [SerializeField] private TextMeshProUGUI titleText;

    [Header("Indentation")]
    [Tooltip("Pixels of TMP rich-text indent per nesting level (question -> answer -> follow-up)")]
    [SerializeField] private int indentPerLevelPx = 24;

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
            // Only show top-level questions up front — follow-ups reveal after their parent is answered
            if (question.parentQuestionRequirement != null) continue;

            SpawnQuestionButton(question, 0, -1);
        }

        panelRoot.SetActive(true);
    }

    private void SpawnQuestionButton(HistoryQuestionTemplate question, int indentLevel, int siblingIndex)
    {
        GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);
        if (siblingIndex >= 0)
            buttonObj.transform.SetSiblingIndex(siblingIndex);

        TextMeshProUGUI label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null)
            label.text = $"<indent={indentLevel * indentPerLevelPx}px>{question.questionText}";

        Button btn = buttonObj.GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => OnQuestionChosen(question, buttonObj, indentLevel, btn));
    }

    private void OnQuestionChosen(HistoryQuestionTemplate question, GameObject buttonObj, int indentLevel, Button btn)
    {
        // stop double-asking the same question
        btn.interactable = false;

        // 1. Resolve this patient's answer from their current stage
        string answerText = question.defaultNegativeAnswer;
        bool isPositive = false;

        DiseaseStage stage = currentPatient != null ? currentPatient.CurrentStage : null;
        if (stage != null)
        {
            HistoryClue clue = stage.historyClues.Find(c => c.questionTemplate == question);
            if (clue != null)
            {
                answerText = clue.patientAnswerText;
                isPositive = true;
            }
        }

        // 2. Drop the answer in directly below the question button
        GameObject answerObj = Instantiate(answerTextPrefab, buttonContainer);
        answerObj.transform.SetSiblingIndex(buttonObj.transform.GetSiblingIndex() + 1);

        TextMeshProUGUI answerLabel = answerObj.GetComponentInChildren<TextMeshProUGUI>();
        if (answerLabel != null)
            answerLabel.text = $"<indent={(indentLevel + 1) * indentPerLevelPx}px><i>{answerText}</i>";

        // 3. Spawn follow-up questions right after the answer
        if (uiManager != null && uiManager.globalHistoryDatabase != null)
        {
            List<HistoryQuestionTemplate> followUps = uiManager.globalHistoryDatabase.allQuestions.FindAll(q =>
                q != null &&
                q.parentQuestionRequirement == question &&
                (!q.requiresPositiveParentAnswer || isPositive));

            int insertIndex = answerObj.transform.GetSiblingIndex() + 1;
            foreach (HistoryQuestionTemplate followUp in followUps)
            {
                SpawnQuestionButton(followUp, indentLevel + 1, insertIndex);
                insertIndex++;
            }
        }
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