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
    Pharmacological,       // ALL drugs — sub-filter by RouteOfAdministration in UI if needed
    Procedure_Surgical, 
    Procedure_Minor, 
    LifeSupport, 
    Counseling, 
    Handoff, 
    Administrative 
}

// Outcome describes effect on DISEASE PROGRESSION, not on vitals/symptoms.
// A drug can be SymptomaticOnly (doesn't change the stage) while still
// having real physiological effects via VitalModifier.
public enum InterventionOutcome 
{ 
    CuresPatient,       // Disease resolved — jump to healed end state
    HaltsProgression,   // Disease stabilized — advance to a "safe" stage but not cured
    WorsensCondition,   // Disease accelerated — stay or jump to a worse stage
    SymptomaticOnly     // Symptoms/vitals affected but disease progression unchanged
}

public enum AdverseTrigger 
{ 
    Never,           // This intervention never triggers its adverse effects in this stage
    Always,          // Always roll for adverse effect regardless of outcome
    IfUnnecessary,   // Only trigger if the drug was SymptomaticOnly (wrong disease)
    IfWrongStage     // Only trigger if the drug WorsensCondition (right drug, wrong timing)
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

public enum StationType 
{
    Chair,
    Bed,
    Billing,
    ImagingBay
}

public enum HistoryCategory 
{ 
    ChiefComplaint,
    HistoryOfPresentingIllness,
    PastMedicalHistory,
    PastSurgicalHistory,
    DrugHistory,
    AllergyHistory,
    FamilyHistory,
    SocialHistory,
    ObstetricGynecological,
    ReviewOfSystems
}

public enum AllergenTag 
{ 
    Penicillin, 
    Cephalosporins,   // Cross-reacts with penicillin ~10% — clinically important to track separately
    Sulfa, 
    NSAIDs, 
    Aspirin,          // Separate from NSAIDs because aspirin-exacerbated respiratory disease is a distinct clinical entity
    Opioids, 
    Latex, 
    Iodine, 
    ContrastDye,      // Separate from iodine — many "iodine allergy" labels are actually contrast reactions
    LocalAnesthetics, 
    Other 
}