using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class TabletViewer : MonoBehaviour
{
    [SerializeField] private InputActionReference viewLogAction;
    [SerializeField] private GameObject tabletPanel;
    [SerializeField] private TMPro.TextMeshProUGUI patientNameHeader;

    [Header("Sections")]
    [SerializeField] private TabletSectionView chartSection;
    [SerializeField] private TabletSectionView historySection;
    [SerializeField] private TabletSectionView examSection;
    [SerializeField] private TabletSectionView labsSection;
    [SerializeField] private TabletSectionView imagingSection;
    [SerializeField] private TabletSectionView bedsideSection;

    [Header("Section Root GameObjects")]
    [SerializeField] private GameObject chartSectionRoot;
    [SerializeField] private GameObject historySectionRoot;
    [SerializeField] private GameObject examSectionRoot;
    [SerializeField] private GameObject labsSectionRoot;
    [SerializeField] private GameObject imagingSectionRoot;
    [SerializeField] private GameObject bedsideSectionRoot;

    [Header("Tab Buttons")]
    [SerializeField] private List<TabletTabButton> tabButtons;

    [Header("List Item Prefab (shared by Imaging + Bedside)")]
    [SerializeField] private GameObject listItemButtonPrefab;

    private PatientController currentTarget;
    private bool isOpen = false;
    private TabletTab currentTab = TabletTab.Chart;

    private List<ImagingResult> currentImagingResults;
    private List<BedsideTestResult> currentBedsideResults;

    private PlayerBedsideResults bedsideResults;
    private PlayerDiagnosisLogic diagnosisLogic;
    private PatientVitalsController vitals;

    private void Awake()
    {
        if (tabletPanel != null) tabletPanel.SetActive(false);
        foreach (var tabButton in tabButtons) tabButton.Initialize(this);
    }

    private void OnEnable() { if (viewLogAction != null) viewLogAction.action.Enable(); }
    private void OnDisable() { if (viewLogAction != null) viewLogAction.action.Disable(); }

    private void Update()
    {
        if (viewLogAction != null && viewLogAction.action.WasPressedThisFrame())
            Toggle();
    }

    public void SetTarget(PatientController patient)
    {
        currentTarget = patient;
        vitals = patient != null ? patient.GetComponent<PatientVitalsController>() : null;

        var player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            bedsideResults = player.GetComponent<PlayerBedsideResults>();
            diagnosisLogic = player.GetComponent<PlayerDiagnosisLogic>();
        }

        if (isOpen) Refresh();
    }

    private void Toggle()
    {
        isOpen = !isOpen;
        if (tabletPanel != null) tabletPanel.SetActive(isOpen);
        if (isOpen) { GameplayInputLock.Instance?.RequestUnlock(); Refresh(); }
        else GameplayInputLock.Instance?.Release();
    }

    public void SwitchTab(TabletTab tab)
    {
        currentTab = tab;
        Refresh();
    }

    private void Refresh()
    {
        if (patientNameHeader != null)
            patientNameHeader.text = currentTarget != null ? currentTarget.name : "No patient selected";

        chartSectionRoot.SetActive(currentTab == TabletTab.Chart);
        historySectionRoot.SetActive(currentTab == TabletTab.History);
        examSectionRoot.SetActive(currentTab == TabletTab.Exam);
        labsSectionRoot.SetActive(currentTab == TabletTab.Labs);
        imagingSectionRoot.SetActive(currentTab == TabletTab.Imaging);
        bedsideSectionRoot.SetActive(currentTab == TabletTab.Bedside);

        if (currentTarget == null) { chartSection.SetText("No patient selected."); return; }

        switch (currentTab)
        {
            case TabletTab.Chart:
                chartSection.SetText(PatientChartFormatter.BuildFullChart(currentTarget, vitals, bedsideResults, diagnosisLogic));
                chartSection.ResetScroll();
                break;
            case TabletTab.History:
                historySection.SetText(PatientChartFormatter.BuildHistory(currentTarget));
                historySection.ResetScroll();
                break;
            case TabletTab.Exam:
                examSection.SetText(PatientChartFormatter.BuildExam(currentTarget));
                examSection.ResetScroll();
                break;
            case TabletTab.Labs:
                labsSection.SetText(PatientChartFormatter.BuildLabs(currentTarget));
                labsSection.ResetScroll();
                break;
            case TabletTab.Bedside:
                BuildBedsideSection();
                bedsideSection.ResetScroll();
                break;
            case TabletTab.Imaging:
                BuildImagingSection();
                imagingSection.ResetScroll();
                break;
        }
    }

    // ===================== IMAGING (list + detail) =====================

    private void BuildImagingSection()
    {
        currentImagingResults = PlayerImagingResults.Instance?.GetResultsFor(currentTarget);
        imagingSection.ClearList();

        if (currentImagingResults == null || currentImagingResults.Count == 0)
        {
            imagingSection.SetText("No imaging ordered yet.");
            imagingSection.ClearImage();
            return;
        }

        for (int i = 0; i < currentImagingResults.Count; i++)
        {
            int capturedIndex = i;
            ImagingResult study = currentImagingResults[i];
            GameObject buttonObj = Instantiate(listItemButtonPrefab, imagingSection.ListContainer);
            var label = buttonObj.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            string flag = study.isAbnormal ? " ⚠" : "";
            if (label != null) label.text = $"{study.requestTemplate.requestName}{flag}";
            var btn = buttonObj.GetComponent<UnityEngine.UI.Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => SelectImagingStudy(capturedIndex));
        }
        SelectImagingStudy(currentImagingResults.Count - 1);
    }

    private void SelectImagingStudy(int index)
    {
        if (currentImagingResults == null || index < 0 || index >= currentImagingResults.Count) return;
        var study = currentImagingResults[index];
        string flag = study.isAbnormal ? " <color=red>[ABNORMAL]</color>" : "";
        imagingSection.SetText($"<b><u>{study.requestTemplate.requestName}</u></b>{flag}\n\n{study.radiologyReport}");
        imagingSection.SetImage(study.resultImage);
    }

    // ===================== BEDSIDE (list + detail, mirrors Imaging) =====================

    private void BuildBedsideSection()
    {
        currentBedsideResults = bedsideResults != null ? bedsideResults.GetResultsFor(currentTarget) : null;
        bedsideSection.ClearList();

        if (currentBedsideResults == null || currentBedsideResults.Count == 0)
        {
            bedsideSection.SetText("No bedside tests performed yet.");
            bedsideSection.ClearImage();
            return;
        }

        for (int i = 0; i < currentBedsideResults.Count; i++)
        {
            int capturedIndex = i;
            BedsideTestResult result = currentBedsideResults[i];
            GameObject buttonObj = Instantiate(listItemButtonPrefab, bedsideSection.ListContainer);
            var label = buttonObj.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            string flag = result.isAbnormal ? " ⚠" : "";
            if (label != null) label.text = $"{result.test.testName}{flag}";
            var btn = buttonObj.GetComponent<UnityEngine.UI.Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => SelectBedsideResult(capturedIndex));
        }
        SelectBedsideResult(currentBedsideResults.Count - 1);
    }

    private void SelectBedsideResult(int index)
    {
        if (currentBedsideResults == null || index < 0 || index >= currentBedsideResults.Count) return;
        var result = currentBedsideResults[index];

        string body;
        if (result.test.IsPanel)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"<b><u>{result.test.testName}</u></b>");
            foreach (var c in result.componentResults)
            {
                string flag = c.isAbnormal ? " <color=red>⚠</color>" : "";
                sb.AppendLine($"{c.componentTemplate?.componentName}: {c.patientValue}{flag}");
            }
            body = sb.ToString();
        }
        else
        {
            string flag = result.isAbnormal ? " <color=red>[ABNORMAL]</color>" : "";
            string valueLine = string.IsNullOrEmpty(result.test.units) ? result.patientValue : $"{result.patientValue} {result.test.units}";
            body = $"<b><u>{result.test.testName}</u></b>{flag}\n\n{valueLine}";
            if (!string.IsNullOrEmpty(result.clinicalNote)) body += $"\n\n{result.clinicalNote}";
        }

        bedsideSection.SetText(body);
        bedsideSection.SetImage(result.resultImage);
    }
}