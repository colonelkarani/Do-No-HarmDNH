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
    public List<AdverseEffect> possibleAdverseEffects = new List<AdverseEffect>();

    [Header("Interaction Timing")]
    [Tooltip("How many seconds after administration this drug still counts as 'in the patient's system' for DrugInteractionRule checks. " +
             "0 = instantaneous/procedural (e.g. a dressing) and is never considered 'in system' for interaction purposes.")]
    public float remainsActiveForSeconds = 0f;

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
    public bool isFatal = false; // If true, patient dies even if it was the right disease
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