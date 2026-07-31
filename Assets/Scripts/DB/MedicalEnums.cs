using UnityEngine;

public enum MedicalSystem 
{ 
    Cardiovascular, Respiratory, Gastrointestinal, Neurological, 
    Musculoskeletal, RenalUrological, HematologyOncology, 
    Endocrine, GeneralConstitutional 
}

public enum LabDiscipline 
{ 
    Hematology, Biochemistry, Microbiology, Urinalysis, 
    Imaging, CardiacDiagnostics, Other 
}

public enum ExamType { Inspection, Auscultation, Percussion, Palpation }

public enum InterventionCategory 
{ 
    Pharmacological_Oral, Pharmacological_IV, Pharmacological_IM, 
    Pharmacological_Topical, Procedure_Surgical, Procedure_Minor, 
    LifeSupport, Counseling, Handoff, Administrative 
}

public enum InterventionOutcome 
{ 
    CuresPatient, HaltsProgression, WorsensCondition, NoEffect 
}

public enum AdverseTrigger 
{ 
    Never, Always, IfUnnecessary, IfWrongStage 
}

public enum TriageUrgency { Routine, Urgent, Critical }

public enum BiologicalSex { Male, Female }

public enum ExamCondition 
{ 
    AlwaysPresent, OnRest, OnInspiration, OnPalpation, 
    OnPercussion, OnDynamicMovement 
}

public enum StageProgressionType
{
    TimeOnly, VitalThreshold, TimeOrVitalThreshold
}

public enum RouteOfAdministration 
{ 
    Oral,               // Swallow pill
    Intravenous_IV,     // IV drip/bolus
    Intramuscular_IM,   // Needle into muscle
    Subcutaneous_SC,    // Needle into fat
    Topical,            // Cream on skin
    Inhaled,            // Puffer
    Rectal,             // Suppository
    None                // For counseling or non-drug interventions
}

public enum ExamAction 
{ 
    None,                     // Finding is just there (e.g., a scar)
    AskToBreatheDeeply,       // Resp exam
    AskToCough,               // Abdominal/Spinal exam
    PressFirmly,              // Palpation
    Percuss,                  // Tapping
    ShineLightInEye,          // Neuro/eye exam
    CheckReflexes,            // Neuro
    AskToWalk,                // MSK
    ListenWithStethoscope     // Auscultation
}