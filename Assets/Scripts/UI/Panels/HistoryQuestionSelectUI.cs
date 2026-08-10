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
    [SerializeField] private GameObject answerEntryPrefab;
    [SerializeField] private TextMeshProUGUI titleText;

    [Header("Indentation")]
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
            if (question.parentQuestionRequirement != null) continue; // top-level only up front 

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
        btn.onClick.AddListener(() => AskQuestion(question, buttonObj, indentLevel, btn, false));

        bool alreadyAsked = PlayerTabletHistory.Instance != null && PlayerTabletHistory.Instance.WasAsked(currentPatient, question);
        if (alreadyAsked)
        {
            // Replay: reconstruct the answer + follow-ups + saved button state without re-saving anything
            AskQuestion(question, buttonObj, indentLevel, btn, true);
        }
    }

    private void AskQuestion(HistoryQuestionTemplate question, GameObject buttonObj, int indentLevel, Button btn, bool isReplay)
    {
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

        if (!isReplay && PlayerTabletHistory.Instance != null)
            PlayerTabletHistory.Instance.MarkAsked(currentPatient, question);

        // 2. Drop the answer entry (text + save buttons) below the question
        GameObject answerObj = Instantiate(answerEntryPrefab, buttonContainer);
        answerObj.transform.SetSiblingIndex(buttonObj.transform.GetSiblingIndex() + 1);

        TextMeshProUGUI answerLabel = answerObj.GetComponentInChildren<TextMeshProUGUI>();
        if (answerLabel != null)
            answerLabel.text = $"<indent={(indentLevel + 1) * indentPerLevelPx}px><i>{answerText}</i>";

        Transform buttonHolder = answerObj.transform.Find("ButtonContainer");
        Button addPositiveBtn = buttonHolder != null ? buttonHolder.Find("AddPositiveBtn")?.GetComponent<Button>() : null;
        Button addNegativeBtn = buttonHolder != null ? buttonHolder.Find("AddNegativeBtn")?.GetComponent<Button>() : null;

        string capturedQuestionText = question.questionText;
        string capturedAnswerText = answerText;

        // Restore any prior save state (for replay) or start fresh (for a live click)
        TabletHistoryEntry savedEntry = PlayerTabletHistory.Instance != null
            ? PlayerTabletHistory.Instance.GetEntryFor(currentPatient, question)
            : null;

        if (savedEntry != null)
        {
            if (addPositiveBtn != null) addPositiveBtn.interactable = !savedEntry.isPositive;
            if (addNegativeBtn != null) addNegativeBtn.interactable = savedEntry.isPositive;
        }

        if (addPositiveBtn != null)
        {
            addPositiveBtn.onClick.RemoveAllListeners();
            addPositiveBtn.onClick.AddListener(() =>
            {
                savedEntry = PlayerTabletHistory.Instance?.SetEntry(currentPatient, question, savedEntry, capturedQuestionText, capturedAnswerText, true);
                addPositiveBtn.interactable = false;
                if (addNegativeBtn != null) addNegativeBtn.interactable = true;
            });
        }

        if (addNegativeBtn != null)
        {
            addNegativeBtn.onClick.RemoveAllListeners();
            addNegativeBtn.onClick.AddListener(() =>
            {
                savedEntry = PlayerTabletHistory.Instance?.SetEntry(currentPatient, question, savedEntry, capturedQuestionText, capturedAnswerText, false);
                addNegativeBtn.interactable = false;
                if (addPositiveBtn != null) addPositiveBtn.interactable = true;
            });
        }

        // 3. Spawn follow-up questions right after the answer (each recursively replays too)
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