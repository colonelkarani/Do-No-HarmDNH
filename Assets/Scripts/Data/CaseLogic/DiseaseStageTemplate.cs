using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The disease-generic definition of a single stage of illness: how it behaves physiologically,
/// how long it lasts, what makes it progress, and what treatments work against it.
///
/// This is shared and reusable across every patient who presents with this stage of this disease -
/// e.g. "STEMI Stage 2: Ongoing Ischemia" can be dragged into a dozen different PatientConditions.
///
/// This does NOT hold anything a specific patient says or shows - that lives in PatientStage
/// (see PatientCondition.cs), which references this template and layers patient-specific
/// clues on top of it.
/// </summary>
[CreateAssetMenu(fileName = "NewDiseaseStage", menuName = "DoNoHarm/Database/Disease Stage Template")]
public class DiseaseStageTemplate : ScriptableObject
{
    [Header("Identity")]
    public string stageName = "e.g., Early Inflammation";

    [Header("Stage Type")]
    public bool isHealedEndState = false;
    public bool isFatalEndState = false;

    [Header("Time & Progression Rules")]
    public float durationInSeconds = 120f;
    public StageProgressionType progressionType = StageProgressionType.TimeOnly;
    public int triggerHeartRateThreshold = -1;
    public int triggerSystolicBPThreshold = -1;

    [Header("Baseline Vitals")]
    [Tooltip("The values the monitor will hover around while the patient is in this stage")]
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

    [Header("Treatment")]
    [Tooltip("What treats, worsens, or has no effect on THIS stage of the disease - regardless of which patient is in it")]
    public List<StageIntervention> availableInterventions = new List<StageIntervention>();
}

[System.Serializable]
public class StageIntervention
{
    public InterventionData intervention;
    public InterventionOutcome outcome;
    public int targetStageIndex = -1; // -1 = default linear advance (index into the PATIENT's stage list, not this template)

    [Header("Risk Assessment")]
    public AdverseTrigger adverseTrigger;
    public AdverseEffect specificEffectToTrigger;
}