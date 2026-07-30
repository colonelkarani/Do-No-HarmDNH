using UnityEngine;
using System.Collections.Generic;

// =========================================================================
// ENUMS: Divided by Medical Systems/Disciplines
// =========================================================================
public enum MedicalSystem 
{ 
    Cardiovascular, 
    Respiratory, 
    Gastrointestinal, 
    Neurological, 
    Musculoskeletal, 
    RenalUrological, 
    HematologyOncology, 
    Endocrine, 
    GeneralConstitutional 
}

public enum LabDiscipline 
{ 
    Hematology, 
    Biochemistry, 
    Microbiology, 
    Urinalysis, 
    Imaging, 
    CardiacDiagnostics, 
    Other 
}

public enum ExamType { Inspection, Auscultation, Percussion, Palpation }


public enum InterventionCategory 
{ 
    Pharmacological_Oral, 
    Pharmacological_IV, 
    Pharmacological_IM, 
    Pharmacological_Topical, 
    Procedure_Surgical, 
    Procedure_Minor, 
    LifeSupport, 
    Counseling, 
    Handoff, // e.g., "Call Surgery"
    Administrative // e.g., "Discharge"
}

public enum InterventionOutcome 
{ 
    CuresPatient,        // Case success!
    HaltsProgression,    // Stops the timer, patient is stable but not cured
    WorsensCondition,    // Hurts the patient
    NoEffect             // Wastes time/resources
}

public enum AdverseTrigger 
{ 
    Never,               // It's a perfectly safe intervention for this case
    Always,              // e.g., Giving Penicillin to a patient with a documented allergy
    IfUnnecessary,       // Doctor gave it when it wasn't indicated (lowers score/harms)
    IfWrongStage         // Giving a stage 3 intervention in stage 1 (e.g., immediate surgery for early mild pain)
}

// =========================================================================
// MAIN SCRIPTABLE OBJECT
// =========================================================================

public class PatientCondition : ScriptableObject
{
    public string conditionName = "e.g., Case 001 - Abdominal Pain";
    
    [Header("The Answer Key (Hidden from player)")]
    [Tooltip("Drag the ONE true diagnosis from your database here")]
    public DifferentialData trueDiagnosis; 

    [Header("Patient Safety Data")]
    [Tooltip("Tags matching InterventionData.containsAllergens — used to check contraindications.")]
    public List<string> knownAllergies = new List<string>();

    [Header("Disease Progression (Stages)")]
    public List<DiseaseStage> stages = new List<DiseaseStage>();
}

// =========================================================================
// NESTED DATA STRUCTURES
// =========================================================================

// UPDATED CLASS for the Patient
[System.Serializable]
public class PatientDifferential
{
    [Tooltip("Drag the DifferentialData from your Global Database here")]
    public DifferentialData differential;
    
    [Tooltip("Check this if THIS is the actual disease the patient has")]
    public bool isCorrectDiagnosis = false;
}


[System.Serializable]
public class DiseaseStage
{
    public string stageName = "e.g., Early Inflammation";
    
    [Header("Time & Baseline Vitals")]
    public float durationInSeconds = 120f;
    
    [Tooltip("The BASELINE values the monitor will hover around")]
    public int heartRate = 75;
    public int systolicBP = 120;
    public int diastolicBP = 80;
    public float oxygenSaturation = 98f;
    public float temperature = 37.0f;
    public int respiratoryRate = 16;

    [Header("Monitor Realism (Physiological Variance)")]
    [Tooltip("How much the monitor numbers bounce around naturally (e.g., HR variance of 2 means it flickers between 78-82)")]
    public int heartRateVariance = 2;
    public int bpVariance = 3;
    public float spo2Variance = 0.5f;
    public float tempVariance = 0.1f;
    public int rrVariance = 1;

    [Header("Physical Examination Findings")]
    [Tooltip("What the doctor finds when examining. We use a string for body part so you can be hyper-specific like 'McBurney's Point' or 'Left 5th Intercostal Space'")]
    public List<ExaminationClue> examinationClues = new List<ExaminationClue>();

    [Header("Investigations & Labs")]
    [Tooltip("Results from test tubes, machines, and imaging")]
    public List<LabResult> labResults = new List<LabResult>();

     [Header("Treatment & Interventions")]
    [Tooltip("What can the doctor do in THIS specific stage?")]
    public List<StageIntervention> availableInterventions = new List<StageIntervention>();
}

[System.Serializable]
public class ExaminationClue
{
    public MedicalSystem system; // Groups it in the UI later
    public ExamType examType;   // Auscultation, Palpation, etc.
    
    [Tooltip("Be hyper-specific: 'Right Lower Quadrant', 'Apex of Heart', 'Posterior Left Lung Base'")]
    public string specificBodyPart; 
    
    [TextArea(3, 5)]
    [Tooltip("e.g., 'Guarding and rebound tenderness present'")]
    public string findingText;

    [Tooltip("Is this finding essential to reaching the correct diagnosis? Used for scoring thoroughness later.")]
    public bool isCriticalFinding = false;

    [Header("Audio (For Auscultation)")]
    [Tooltip("Drag the audio clip of the heart/lung/bowel sound here")]
    public AudioClip auscultationAudio;
}

[System.Serializable]
public class LabResult
{
    public LabDiscipline discipline; // Groups it in the UI (e.g., Hematology)
    
    [Tooltip("Name of the specific test or machine (e.g., 'Complete Blood Count', 'Urine Dipstick', 'ECG')")]
    public string specificTestName; 
    
    [TextArea(3, 5)]
    [Tooltip("The exact text that prints out (e.g., 'WBC: 15,000/µL (Normal: 4,500-11,000)\\nHb: 13.5 g/dL')")]
    public string resultText;
}


// =========================================================================
// THE BRIDGE: Links the global intervention to the specific disease stage
// =========================================================================
[System.Serializable]
public class StageIntervention
{
    [Tooltip("Drag the Intervention from your database here")]
    public InterventionData intervention;

    [Tooltip("What happens to the patient if the doctor does this RIGHT NOW?")]
    public InterventionOutcome outcome;

    [Header("Risk Assessment")]
    [Tooltip("Under what circumstances do the adverse effects trigger?")]
    public AdverseTrigger adverseTrigger;

    [Tooltip("If triggered, WHICH specific adverse effect happens? (Select from the list on the Intervention Data)")]
    public AdverseEffect specificEffectToTrigger;
}