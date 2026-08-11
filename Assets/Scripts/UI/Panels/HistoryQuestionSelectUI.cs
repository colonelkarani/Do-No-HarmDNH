using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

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
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    public void Show(PatientController patient, UIManager manager, string title, List<HistoryQuestionTemplate> questions)
    {
        currentPatient = patient;
        uiManager = manager;

        if (titleText != null) titleText.text = title;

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
            AskQuestion(question, buttonObj, indentLevel, btn, true);
        }
    }

    private void AskQuestion(HistoryQuestionTemplate question, GameObject buttonObj, int indentLevel, Button btn, bool isReplay)
    {
        btn.interactable = false;

        string answerText = question.defaultNegativeAnswer;
        string chartNote = !string.IsNullOrEmpty(question.defaultNegativeChartNote) ? question.defaultNegativeChartNote : question.defaultNegativeAnswer;
        bool isPositive = false;

        DiseaseStage stage = currentPatient != null ? currentPatient.CurrentStage : null;
        HistoryClue clue = null;
        if (stage != null)
        {
            clue = stage.historyClues.Find(c => c.questionTemplate == question);
            if (clue != null)
            {
                answerText = clue.patientAnswerText;
                chartNote = !string.IsNullOrEmpty(clue.chartNote) ? clue.chartNote : clue.patientAnswerText;
                isPositive = true;
            }
        }

        if (!isReplay && PlayerTabletHistory.Instance != null)
            PlayerTabletHistory.Instance.MarkAsked(currentPatient, question);

        GameObject answerObj = Instantiate(answerEntryPrefab, buttonContainer);
        answerObj.transform.SetSiblingIndex(buttonObj.transform.GetSiblingIndex() + 1);

        TextMeshProUGUI answerLabel = answerObj.GetComponentInChildren<TextMeshProUGUI>();
        if (answerLabel != null)
            answerLabel.text = $"<indent={(indentLevel + 1) * indentPerLevelPx}px><i>{answerText}</i>";

        Transform buttonHolder = answerObj.transform.Find("ButtonContainer");
        Button addPositiveBtn = buttonHolder != null ? buttonHolder.Find("AddPositiveBtn")?.GetComponent<Button>() : null;
        Button addNegativeBtn = buttonHolder != null ? buttonHolder.Find("AddNegativeBtn")?.GetComponent<Button>() : null;

        string capturedQuestionText = question.questionText;
        string capturedChartNote = chartNote;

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
                savedEntry = PlayerTabletHistory.Instance?.SetEntry(currentPatient, question, savedEntry, capturedQuestionText, capturedChartNote, true);
                addPositiveBtn.interactable = false;
                if (addNegativeBtn != null) addNegativeBtn.interactable = true;
            });
        }

        if (addNegativeBtn != null)
        {
            addNegativeBtn.onClick.RemoveAllListeners();
            addNegativeBtn.onClick.AddListener(() =>
            {
                savedEntry = PlayerTabletHistory.Instance?.SetEntry(currentPatient, question, savedEntry, capturedQuestionText, capturedChartNote, false);
                addNegativeBtn.interactable = false;
                if (addPositiveBtn != null) addPositiveBtn.interactable = true;
            });
        }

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
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void ClearButtons()
    {
        for (int i = buttonContainer.childCount - 1; i >= 0; i--)
            Destroy(buttonContainer.GetChild(i).gameObject);
    }
}