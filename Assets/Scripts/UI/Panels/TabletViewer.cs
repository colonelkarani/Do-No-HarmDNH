using UnityEngine;
using UnityEngine.InputSystem;
using System.Text;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class TabletViewer : MonoBehaviour
{
    [SerializeField] private InputActionReference viewLogAction;
    [SerializeField] private GameObject tabletPanel;
    [SerializeField] private TMPro.TextMeshProUGUI patientNameHeader;

    [Header("Sections")]
    [SerializeField] private TabletSectionView historySection;
    [SerializeField] private TabletSectionView examSection;
    [SerializeField] private TabletSectionView labsSection;
    [SerializeField] private TabletSectionView imagingSection;
    [SerializeField] private TabletSectionView bedsideSection;

    [Header("Section Root GameObjects (for SetActive toggling)")]
    [SerializeField] private GameObject historySectionRoot;
    [SerializeField] private GameObject examSectionRoot;
    [SerializeField] private GameObject labsSectionRoot;
    [SerializeField] private GameObject imagingSectionRoot;
    [SerializeField] private GameObject bedsideSectionRoot;


    [Header("Tab Buttons")]
    [SerializeField] private List<TabletTabButton> tabButtons;

    [Header("List Item Prefab (for Imaging study list)")]
    [SerializeField] private GameObject listItemButtonPrefab;

    private PatientController currentTarget;
    private bool isOpen = false;
    private TabletTab currentTab = TabletTab.History;
    private List<ImagingResult> currentImagingResults;
    private int selectedImagingIndex = -1;
    private PlayerBedsideResults bedsideResults;
    private void Awake()
    {
        if (tabletPanel != null) tabletPanel.SetActive(false);

        foreach (var tabButton in tabButtons)
            tabButton.Initialize(this);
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
        if (isOpen) Refresh();

        // Cache the player's bedside results component (assuming player is in scene)
        var player = FindFirstObjectByType<PlayerController>();
        if (player != null)
            bedsideResults = player.GetComponent<PlayerBedsideResults>();
    }

private void Toggle()
{
    isOpen = !isOpen;
    if (tabletPanel != null) tabletPanel.SetActive(isOpen);

    if (isOpen)
    {
        GameplayInputLock.Instance?.RequestUnlock();
        Refresh();
    }
    else
    {
        GameplayInputLock.Instance?.Release();
    }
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

        // Show only the active section
        historySectionRoot.SetActive(currentTab == TabletTab.History);
        examSectionRoot.SetActive(currentTab == TabletTab.Exam);
        labsSectionRoot.SetActive(currentTab == TabletTab.Labs);
        imagingSectionRoot.SetActive(currentTab == TabletTab.Imaging);

        if (currentTarget == null)
        {
            historySection.SetText("No patient selected.");
            return;
        }

        switch (currentTab)
        {
            case TabletTab.History:
                historySection.SetText(BuildHistoryText());
                historySection.ResetScroll();
                break;
            case TabletTab.Exam:
                examSection.SetText(BuildExamText());
                examSection.ResetScroll();
                break;
            case TabletTab.Labs:
                labsSection.SetText(BuildLabsText());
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

    private string BuildHistoryText()
    {
        var record = PlayerTabletHistory.Instance?.GetOrCreateRecord(currentTarget);
        if (record == null) return "No history taken yet.";

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("<b>Important Positives</b>");
        foreach (var e in record.importantPositives)
            sb.AppendLine(e.answerText);

        sb.AppendLine("\n<b>Negatives</b>");
        foreach (var e in record.generalFindings)
            sb.AppendLine(e.answerText);

        return sb.ToString();
    }

    private string BuildExamText()
    {
        var record = PlayerTabletExam.Instance?.GetOrCreateRecord(currentTarget);
        if (record == null) return "No examination performed yet.";

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("<b>Important Positives</b>");
        foreach (var e in record.importantPositives)
            sb.AppendLine($"{e.bodyPart}: {e.findingText}");

        sb.AppendLine("\n<b>Negatives</b>");
        foreach (var e in record.generalFindings)
            sb.AppendLine($"{e.bodyPart}: {e.findingText}");

        return sb.ToString();
    }

    private string BuildLabsText()
    {
        var labResults = PlayerLabResults.Instance?.GetResultsFor(currentTarget);
        if (labResults == null || labResults.Count == 0) return "No lab results yet.";

        StringBuilder sb = new StringBuilder();
        foreach (var panelResult in labResults)
        {
            sb.AppendLine($"<b><u>{panelResult.panelTemplate.panelName}</u></b>");
            foreach (var component in panelResult.componentResults)
            {
                string testName = component.componentTemplate.testComponentName;
                string units = component.componentTemplate.units;
                string valueWithUnits = string.IsNullOrEmpty(units) ? component.patientValue : $"{component.patientValue} {units}";

                if (component.isAbnormal)
                    sb.AppendLine($"  {testName}: <color=red>{valueWithUnits} ⚠</color>");
                else
                    sb.AppendLine($"  {testName}: {valueWithUnits}");
            }
            sb.AppendLine();
        }

        return sb.ToString();
    }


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
            TextMeshProUGUI label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();

            string flag = study.isAbnormal ? " ⚠" : "";
            if (label != null) label.text = $"{study.requestTemplate.requestName}{flag}";

            Button btn = buttonObj.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => SelectImagingStudy(capturedIndex));
        }

        // Default to showing the most recent study, same as before, but now it's just the initial selection
        SelectImagingStudy(currentImagingResults.Count - 1);
    }

    private void BuildBedsideSection()
    {
        var results = bedsideResults.GetResultsFor(currentTarget);
        if (results == null || results.Count == 0)
        {
            bedsideSection.SetText("No bedside tests performed yet.");
            return;
        }

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (var result in results)
        {
            string flag = result.isAbnormal ? " <color=red>⚠ ABORMAL</color>" : "";
            sb.AppendLine($"<b>{result.test.testName}</b>{flag}");
            sb.AppendLine($"  {result.patientValue} {result.test.units}");
            sb.AppendLine();
        }
        bedsideSection.SetText(sb.ToString());
    }

    private void SelectImagingStudy(int index)
    {
        if (currentImagingResults == null || index < 0 || index >= currentImagingResults.Count) return;

        selectedImagingIndex = index;
        ImagingResult study = currentImagingResults[index];

        string flag = study.isAbnormal ? " <color=red>[ABNORMAL]</color>" : "";
        imagingSection.SetText($"<b><u>{study.requestTemplate.requestName}</u></b>{flag}\n\n{study.radiologyReport}");
        imagingSection.SetImage(study.resultImage);
    }
} 