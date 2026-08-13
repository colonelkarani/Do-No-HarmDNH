using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewPatientCondition", menuName = "DoNoHarm/Database/Patient Condition")]
public class PatientCondition : ScriptableObject
{
    public string conditionName = "e.g., Case 001 - Abdominal Pain";

    [Header("The Answer Key (Hidden from player)")]
    public List<DifferentialData> trueDiagnoses = new List<DifferentialData>();

    [Header("The Differential Pool (What the player sees)")]
    [Tooltip("The pool of likely suspects. The true diagnoses MUST exist somewhere in this list.")]
    public List<DifferentialData> caseSpecificDifferentials = new List<DifferentialData>();

    [Header("Triage")]
    public TriageUrgency urgency = TriageUrgency.Routine;

    // on PatientCondition
[Tooltip("Index into 'stages' the patient starts at — should be somewhere between the healed stage and the worst stage.")]
public int startingStageIndex = 0;

    [Header("Disease Progression (Stages)")]
    [Tooltip("Each entry pairs a reusable DiseaseStageTemplate with THIS patient's specific answers and findings for that stage.")]
    public List<PatientStage> stages = new List<PatientStage>();
}

/// <summary>
/// One stage of THIS patient's journey through their condition. Points at a reusable
/// DiseaseStageTemplate for the physiology/timing/treatment-response (see DiseaseStageTemplate.cs),
/// and adds only what's unique to this specific patient at this stage: what they say, what you
/// find on exam, their lab/imaging results.
/// </summary>
[System.Serializable]
public class PatientStage
{
    [Tooltip("The reusable disease-stage definition this patient's stage is based on")]
    public DiseaseStageTemplate template;

    [Header("History Findings (What the patient tells you)")]
    [Tooltip("The specific questions the patient will answer positively in this stage")]
    public List<HistoryClue> historyClues = new List<HistoryClue>();

    [Header("Physical Examination Findings")]
    public List<ExaminationClue> examinationClues = new List<ExaminationClue>();

    [Header("Investigations & Labs")]
    public List<LabResult> labResults = new List<LabResult>();
    public List<LabPanelResult> panelResults = new List<LabPanelResult>();
    [Header("Bedside Tests")]
    [Tooltip("The normal range key to use for bedside tests at this stage. e.g., 'Fasting', 'PostPrandial', 'Random'. Leave empty to use the test's default range.")]
    public string bedsideNormalRangeKey = "Random";

    [Tooltip("Authored results for specific bedside tests at THIS stage. Overrides random generation.")]
    public List<BedsideTestResult> authoredBedsideResults = new List<BedsideTestResult>();

    [Header("Imaging")]
    public List<ImagingResult> imagingResults = new List<ImagingResult>();
}

[System.Serializable]
public class HistoryClue
{
    [Tooltip("LINK: Which question from the global list is positive for THIS patient?")]
    public HistoryQuestionTemplate questionTemplate;
    [TextArea(2, 3)]
    [Tooltip("What THIS specific patient says when asked this question")]
    public string patientAnswerText;
    [Tooltip("Short chart-note version for the tablet. Leave empty to reuse the full answer above.")]
    public string chartNote;
    [Tooltip("Is this a critical red-flag symptom that heavily points to the true diagnosis?")]
    public bool isCriticalRedFlag = false;
}

[System.Serializable]
public class ExaminationClue
{
    [Tooltip("LINK: which site from the global list is positive for THIS patient?")]
    public ExaminationTemplate examTemplate;
    [TextArea(3, 5)]
    [Tooltip("What THIS specific patient shows/sounds like at this site")]
    public string positiveFindingText;
    public bool isCriticalFinding = false;

    [Header("Audio")]
    public AudioClip auscultationAudio;

    [Header("Visual Evidence")]
    public Sprite visualEvidence;
}

[System.Serializable]
public class ImagingResult
{
    public ImagingRequestTemplate requestTemplate;
    public Sprite resultImage;
    [TextArea(2, 4)] public string radiologyReport;
    public bool isAbnormal = false;
}