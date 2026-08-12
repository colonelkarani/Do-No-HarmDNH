using UnityEngine;
using System.Collections.Generic;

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

 [Header("Allergen Cross-Reference")]
    [Tooltip("Which allergen tags apply to this drug? Matched against PatientProfile.knownAllergies at runtime. Enum — not free text.")]
    public List<AllergenTag> containsAllergens = new List<AllergenTag>();

    [Header("Known Adverse Effects")]
    [Tooltip("The complete side-effect profile for this drug. Authored ONCE here. StageIntervention references INTO this list by index.")]
    public List<AdverseEffect> possibleAdverseEffects = new List<AdverseEffect>();

    [Header("Physiological Effects")]
    public List<VitalModifier> vitalModifiers = new List<VitalModifier>();

    [Header("Redosing")]
    [Tooltip("Minimum real-time seconds before this can be given again to the same patient. 0 = no limit. Prevents spam-clicking GTN/epinephrine.")]
    [Min(0f)]
    public float minRedoseIntervalSeconds = 0f;
}

// =========================================================================
// ADVERSE EFFECT DATA
// =========================================================================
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

// Add this inside InterventionData.cs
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