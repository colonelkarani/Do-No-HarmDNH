using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class ExamSiteSelectUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private GameObject answerEntryPrefab;
    [SerializeField] private TextMeshProUGUI titleText;

    private PatientController currentPatient;
    private UIManager uiManager;

    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    public void Show(PatientController patient, UIManager manager, MedicalSystem system, ExamType type, List<ExaminationTemplate> sites)
    {
        currentPatient = patient;
        uiManager = manager;

        if (titleText != null)
            titleText.text = $"{FormatEnumName(system.ToString())} — {FormatEnumName(type.ToString())}";

        ClearButtons();

        foreach (ExaminationTemplate site in sites)
        {
            if (site == null) continue;
            SpawnSiteButton(site);
        }

        panelRoot.SetActive(true);
    }

    private void SpawnSiteButton(ExaminationTemplate site)
    {
        GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);

        TextMeshProUGUI label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null)
            label.text = site.specificBodyPart;

        Button btn = buttonObj.GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => ExamineSite(site, buttonObj, btn, false));

        bool alreadyPerformed = PlayerTabletExam.Instance != null &&
            PlayerTabletExam.Instance.WasPerformed(currentPatient, site);

        if (alreadyPerformed)
        {
            // Replay: reconstruct the finding + saved button state without re-marking
            ExamineSite(site, buttonObj, btn, true);
        }
    }

    private void ExamineSite(ExaminationTemplate site, GameObject buttonObj, Button btn, bool isReplay)
    {
        btn.interactable = false;

        // 1. Resolve this patient's finding from their current stage
        string findingText = site.defaultNegativeFinding;
        bool isPositive = false;

        DiseaseStage stage = currentPatient != null ? currentPatient.CurrentStage : null;
        if (stage != null)
        {
            ExaminationClue clue = stage.examinationClues.Find(c => c.examTemplate == site);
            if (clue != null)
            {
                findingText = clue.positiveFindingText;
                isPositive = true;
            }
        }

        if (!isReplay && PlayerTabletExam.Instance != null)
            PlayerTabletExam.Instance.MarkPerformed(currentPatient, site);

        // 2. Drop the finding entry (text + save buttons) below the site button
        GameObject answerObj = Instantiate(answerEntryPrefab, buttonContainer);
        answerObj.transform.SetSiblingIndex(buttonObj.transform.GetSiblingIndex() + 1);

        TextMeshProUGUI answerLabel = answerObj.GetComponentInChildren<TextMeshProUGUI>();
        if (answerLabel != null)
            answerLabel.text = $"<i>{findingText}</i>";

        Transform buttonHolder = answerObj.transform.Find("ButtonContainer");
        Button addPositiveBtn = buttonHolder != null ? buttonHolder.Find("AddPositiveBtn")?.GetComponent<Button>() : null;
        Button addNegativeBtn = buttonHolder != null ? buttonHolder.Find("AddNegativeBtn")?.GetComponent<Button>() : null;

        string capturedBodyPart = site.specificBodyPart;
        string capturedFindingText = findingText;

        TabletExamEntry savedEntry = PlayerTabletExam.Instance != null
            ? PlayerTabletExam.Instance.GetEntryFor(currentPatient, site)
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
                savedEntry = PlayerTabletExam.Instance?.SetEntry(currentPatient, site, savedEntry, capturedBodyPart, capturedFindingText, true);
                addPositiveBtn.interactable = false;
                if (addNegativeBtn != null) addNegativeBtn.interactable = true;
            });
        }

        if (addNegativeBtn != null)
        {
            addNegativeBtn.onClick.RemoveAllListeners();
            addNegativeBtn.onClick.AddListener(() =>
            {
                savedEntry = PlayerTabletExam.Instance?.SetEntry(currentPatient, site, savedEntry, capturedBodyPart, capturedFindingText, false);
                addNegativeBtn.interactable = false;
                if (addPositiveBtn != null) addPositiveBtn.interactable = true;
            });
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