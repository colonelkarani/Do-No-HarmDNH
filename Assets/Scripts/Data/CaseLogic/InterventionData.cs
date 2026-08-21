using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewIntervention", menuName = "DoNoHarm/Database/Intervention")]
public class InterventionData : ScriptableObject
{
    [Header("Basic Info")]
    public string interventionName;
    public InterventionCategory category;
    [TextArea(2, 4)] public string description;

    [Header("Pharmacological Details")]
    public RouteOfAdministration route;
    public string dosage;
    [TextArea(2, 3)] public string safetyPrecautions;

    [Header("Primary Item")]
    [Tooltip("The main item the player must have in their inventory to trigger this action (e.g., the actual drug vial, the syringe)")]
    public ItemData primaryItem;

    [Header("Procedural Kit Requirements")]
    [Tooltip("ALL other items needed to safely perform this intervention (e.g., Gloves, Swab, Tourniquet). Uses the same KitRequirement system as Labs!")]
    public List<KitRequirement> proceduralKitRequirements = new List<KitRequirement>();

    [Header("Safety & Interactions")]
    [Tooltip("Which allergens this intervention contains. Cross-checked against PatientProfile.knownAllergies by asset reference, not by name.")]
    public List<AllergenData> containsAllergens = new List<AllergenData>();

    [Tooltip("Fires if the patient is allergic to any entry in containsAllergens above. Explicit — never inferred from list order.")]
    public AdverseEffect allergicReactionEffect;

    [Tooltip("Fires if this intervention is given to a patient whose current disease has NO StageIntervention entry for it anywhere in its stage list (i.e., it isn't indicated for this condition at all).")]
    public AdverseEffect inappropriateUseEffect;

    public List<AdverseEffect> possibleAdverseEffects = new List<AdverseEffect>();

    [Header("Availability")]
    [Tooltip("If true, the player must be holding primaryItem to perform this. False = always available from the action menu (counselling, handoff, CPR without equipment, etc).")]
    public bool requiresPrimaryItem = true;

    [Header("Timing")]
    [Tooltip("How long this takes to perform, e.g. a counselling conversation or a minor procedure. 0 = instant.")]
    public float performDuration = 0f;

[Header("Procedural Prerequisites")]
[Tooltip("Interventions that MUST already have been administered to this patient before this one is available. " +
         "E.g. IV Contrast requires IV Cannula Placement first.")]
public List<InterventionData> requiresPriorInterventions = new List<InterventionData>();

[Header("Lab Safety Preconditions")]
[Tooltip("Lab values that should be checked before this is given. Missing entirely = blocked with a warning. " +
         "Checked but out of range = allowed, but risks effectIfViolated firing (a real consequence, not a UI block).")]
public List<LabSafetyPrecondition> safetyPreconditions = new List<LabSafetyPrecondition>();

    [Header("Interaction Timing")]
    [Tooltip("How many seconds after administration this drug still counts as 'in the patient's system' for DrugInteractionRule checks. " +
             "0 = instantaneous/procedural (e.g. a dressing) and is never considered 'in system' for interaction purposes.")]
    public float remainsActiveForSeconds = 0f;

    [Header("Overdose / Repeat Dosing")]
    [Tooltip("How many doses of THIS drug can be active in the patient's system at once (within remainsActiveForSeconds) before it's an overdose. 0 = tracking disabled.")]
    public int maxSafeDosesInSystem = 0;
    [Tooltip("Fires when a dose would push the patient over maxSafeDosesInSystem.")]
    public AdverseEffect overdoseEffect;

    [Header("Physiological Effects")]
    public List<VitalModifier> vitalModifiers = new List<VitalModifier>();
}

[System.Serializable]
public class AdverseEffect
{
    public string effectName = "e.g., Anaphylaxis, Fluid Overload";
    [TextArea(2, 3)]
    public string clinicalDescription = "e.g., Patient develops sudden shortness of breath and urticaria.";
    [Header("Gameplay Penalties")]
    public int reputationPenalty = -10;
    public int burnoutIncrease = 5;
    public bool isFatal = false; // instant death, no window — only used if reactionStageTemplate is left empty
    [Header("Physiological Reaction")]
    [Tooltip("If set, this effect pushes the patient into a dedicated reaction stage (own vitals, own timer, own treatable interventions) instead of an instant outcome. Patient returns to their prior disease stage once resolved, or dies if the reaction's own isFatalEndState is reached untreated. Leave empty for effects with no distinct physiological signature.")]
    public DiseaseStageTemplate reactionStageTemplate;
}

[System.Serializable]
public struct VitalModifier
{
    [Header("Heart Rate")]
    public int heartRateChange;

    [Header("Blood Pressure")]
    public int systolicBPChange;
    public int diastolicBPChange;

    [Header("Oxygen & Respiration")]
    public float oxygenSaturationChange;
    public int respiratoryRateChange;

    [Header("Timing")]
    [Tooltip("How many seconds does it take for this drift to fully take effect? (0 = Instant)")]
    public float timeToPeakEffect;
    [Tooltip("How long does the effect last before wearing off? (0 = Permanent for this stage)")]
    public float durationOfEffect;
}

[System.Serializable]
public class LabSafetyPrecondition
{
    public LabTestTemplate requiredTest;
    public ComparisonType comparison;
    public float thresholdValue;
    [TextArea(1, 2)]
    [Tooltip("Shown in the intervention list if this lab hasn't been checked yet, e.g. 'Check renal function first'.")]
    public string warningIfMissing;
    [Tooltip("Fires if given despite this value violating the threshold — e.g. Contrast-Induced Nephropathy.")]
    public AdverseEffect effectIfViolated;
}