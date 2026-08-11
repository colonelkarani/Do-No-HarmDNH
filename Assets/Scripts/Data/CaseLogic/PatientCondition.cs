using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewPatientCondition", menuName = "DoNoHarm/Database/Patient Condition")]
public class PatientCondition : ScriptableObject
{
    public string conditionName = "e.g., Case 001 - Abdominal Pain";
    
    [Header("The Answer Key (Hidden from player)")]
    public List<DifferentialData> trueDiagnoses =  new List<DifferentialData>(); 


    [Header("The Differential Pool (What the player sees)")]
    [Tooltip("The pool of likely suspects. The true diagnoses MUST exist somewhere in this list.")]
    public List<DifferentialData> caseSpecificDifferentials = new List<DifferentialData>();

    [Header("Triage")]
    public TriageUrgency urgency = TriageUrgency.Routine;

    [Header("Disease Progression (Stages)")]
    public List<DiseaseStage> stages = new List<DiseaseStage>();
}

// =========================================================================
// DISEASE STAGES & EXAMINATIONS
// =========================================================================

[System.Serializable]
public class DiseaseStage
{
    public string stageName = "e.g., Early Inflammation";

    [Header("Stage Type")]
    public bool isHealedEndState = false;
    public bool isFatalEndState = false;
    
    [Header("Time & Baseline Vitals")]
    public float durationInSeconds = 120f;

    [Header("Progression Rules")]
    public StageProgressionType progressionType = StageProgressionType.TimeOnly;
    public int triggerHeartRateThreshold = -1; 
    public int triggerSystolicBPThreshold = -1;
    
    [Tooltip("The BASELINE values the monitor will hover around")]
    public int heartRate = 75;
    public int systolicBP = 120;
    public int diastolicBP = 80;
    public float oxygenSaturation = 98f;
    public float temperature = 37.0f;
    public int respiratoryRate = 16;

    [Header("Monitor Realism (Physiological Variance)")]
    public int heartRateVariance = 2;
    public int bpVariance = 3;
    public float spo2Variance = 0.5f;
    public float tempVariance = 0.1f;
    public int rrVariance = 1;

    [Header("History Findings (What the patient tells you)")]
    [Tooltip("The specific questions the patient will answer positively in this stage")]
    public List<HistoryClue> historyClues = new List<HistoryClue>();

    [Header("Physical Examination Findings")]
    public List<ExaminationClue> examinationClues = new List<ExaminationClue>();

    [Header("Investigations & Labs")]
    public List<LabResult> labResults = new List<LabResult>();
    public List<LabPanelResult> panelResults = new List<LabPanelResult>();

    [Header("Imaging")]
    public List<ImagingResult> imagingResults = new List<ImagingResult>();

    [Header("Treatment & Interventions")]
    public List<StageIntervention> availableInterventions = new List<StageIntervention>();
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

// =========================================================================
// INTERVENTIONS BRIDGE
// =========================================================================

[System.Serializable]
public class StageIntervention
{
    public InterventionData intervention;
    public InterventionOutcome outcome;
    public int targetStageIndex = -1; // -1 = default linear advance

    [Header("Risk Assessment")]
    public AdverseTrigger adverseTrigger;
    public AdverseEffect specificEffectToTrigger;
}

[System.Serializable]
public class ImagingResult
{
    public ImagingRequestTemplate requestTemplate;
    public Sprite resultImage;
    [TextArea(2, 4)] public string radiologyReport;
    public bool isAbnormal = false;
}