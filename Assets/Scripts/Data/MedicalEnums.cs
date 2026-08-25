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

public enum ExamType
{
    // ----- Traditional (Resp/Cardio/GI) -----
    Inspection,
    Auscultation,
    Percussion,
    Palpation,

    // ----- Neurological -----
    CranialNerves,
    MotorExamination,
    SensoryExamination,
    Reflexes,
    Coordination,
    Gait,

    // ----- Musculoskeletal -----
    InspectionMSK,
    PalpationMSK,
    RangeOfMotion,
    SpecialTests,

    // ----- Ophthalmology / Eye -----
    VisualAcuity,
    Pupils,
    Fundoscopy,
    ExtraocularMovements,

    // ----- ENT -----
    Otoscopy,
    Rhinoscopy,
    ThroatExam,
    HearingTest,

    // ----- Psychiatry / Mental Status Exam (MSE) -----
    MSEAppearance,
    MSEBehavior,
    MSESpeech,
    MSEMood,
    MSEAffect,
    MSECognition,
    MSEInsightJudgment,

    // ----- General / Dermatology -----
    GeneralInspection,
    SkinExam
}

public enum InterventionCategory 
{ 
    Pharmacological_Oral, Pharmacological_IV, Pharmacological_IM, 
    Pharmacological_Topical, Procedure_Surgical, Procedure_Minor, 
    LifeSupport, Counseling, Handoff, Administrative 
}

public enum InterventionOutcome
{
    CuresPatient, HaltsProgression, WorsensCondition, ImprovesCondition, NoEffect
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

public enum KitRequirementType 
{ 
    RequiredToProceed,   // The test CANNOT happen without this (e.g., the EDTA Tube)
    SafetyRequired,      // The test happens, but triggers a hygiene penalty if missing (e.g., Gloves)
    BestPractice         // Optional, but missing it lowers the final score slightly (e.g., using the alcohol swab properly)
}

public enum ItemUsageType 
{ 
    SingleUse,        // Needles, test tubes, syringes (Destroyed/Disposed after 1 use)
    MultiUse,         // Stethoscopes, thermometers, ophthalmoscopes (Cleaned between patients)
    Consumable        // Coffee, burgers (Destroyed when used, goes into player's "stomach")
}

public enum ItemState 
{ 
    Unused,           // Fresh out of the cupboard/box
    InUse,            // Opened or currently equipped
    Used,             // Finished its purpose (e.g., a needle after drawing blood)
    Contaminated      // Touched something dirty without gloves, or used on an infectious patient
}

public enum DisposalMethod 
{ 
    None,             // Reusable items don't get disposed
    BiodegradableOrganicWasteBin,     
    BiohazardBin, 
    GeneralWasteBin, 
    RecyclablesBin, 
    SanitaryMedicalWasteBin, 
    SharpsBin        
}

public enum ItemCategory
{
    Diagnostic,      // BP cuff, thermometer, stethoscope, pulse ox
    Medication,
    Consumable,       // coffee, burger, etc.
    ProcedureTool,
    Miscellaneous
}

public enum BodyRegion 
{ 
    Chest, 
    Abdomen, 
    Head, 
    Neck, 
    Back, 
    LeftArm, 
    RightArm 
}

public enum SampleSourceType
{
    VenousBlood,
    ArterialBlood,
    Urine,
    Sputum,
    Stool,
    CSF,
    Swab,
    Other
}

public enum SampleState
{
    Collected,
    Processing,
    Processed,
    Contaminated // e.g. wrong tube, no gloves, dropped — future hook
}

public enum SampleCollectionMethod
{
    Venipuncture,
    ArterialPuncture,
    CleanCatchUrine,
    CatheterUrine,
    Swab,
    SputumCollection,
    StoolCollection,
    LumbarPuncture
}

public enum ImagingModality
{
    XRay,
    CT,
    Ultrasound,
    MRI
}

public enum StationType { Chair, Bed, Billing, ImagingBay, Discharge, Surgery, WaitingRoom }

public enum HistoryCategory 
{ 
    SystemicReview,
    PastMedicalHistory,
    PastSurgicalHistory,
    DrugHistory,
    AllergyHistory,
    FamilyHistory,
    SocialHistory,
    ObstetricGynecological,
}

public enum TabletTab {Chart, History, Exam, Labs, Imaging, Bedside }

// MedicalEnums.cs
public enum MachineType { None, ECG, PortableUltrasound, CrashCart }

public enum ComparisonType { LessThan, LessThanOrEqual, GreaterThan, GreaterThanOrEqual }

public enum DeathCause
{
    NaturalProgression,       // disease ran its course untreated — case was hard, or player was slow, but no direct error
    WrongTreatment,           // intervention actively worsened the condition, or was given for the wrong stage/indication
    AllergicReaction,         // known allergy, on the chart, administered anyway
    Overdose,                 // repeat dosing exceeded the safe threshold
    DrugInteraction,          // two interacting drugs given together
    MissedSafetyPrecondition, // e.g. contrast given without checking renal function, and it was out of range
    UntreatedReaction         // an adverse reaction (of any origin) was left untreated until its own timer killed the patient
}
