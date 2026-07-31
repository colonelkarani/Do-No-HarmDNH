using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewIntervention", menuName = "DoNoHarm/Database/Intervention")]
public class InterventionData : ScriptableObject
{
    [Header("Basic Info")]
    public string interventionName = "e.g., IV Paracetamol";
    public InterventionCategory category;
    
    [TextArea(2, 4)]
    public string description;

    [Header("Requirements")]
    [Tooltip("Does the doctor need to be holding a specific item in their pocket to do this? (Leave blank if not)")]
    public ItemData requiredItem; // Links to the item system we built on Day 1!

    // ADD:
    [Header("Safety")]
    [Tooltip("Tags this drug/procedure contains, matched against a patient's knownAllergies (e.g. \"penicillin\").")]
    public List<string> containsAllergens = new List<string>();

    [Header("Potential Adverse Effects Library")]
    [Tooltip("List ALL possible bad things this intervention can cause in general")]
    public List<AdverseEffect> possibleAdverseEffects = new List<AdverseEffect>();

    [Header("Physiological Effects (Vital Drifting)")]
    [Tooltip("How does this intervention dynamically alter the monitor over time?")]
    public List<VitalModifier> vitalModifiers = new List<VitalModifier>();

    // ADD:
    /// <summary>
    /// Returns true if this intervention shares any allergen tag with the
    /// patient's known allergies — i.e. it should NOT be given.
    /// </summary>
    public bool IsContraindicatedFor(List<string> patientAllergies)
    {
        if (patientAllergies == null || containsAllergens == null) return false;

        foreach (string allergen in containsAllergens)
        {
            if (patientAllergies.Contains(allergen))
                return true;
        }
        return false;
    }

    [Header("Pharmacological Details (Leave blank for non-drugs)")]
    [Tooltip("e.g., '1g', '500mg', '10 units'")]
    public string dosage;
    
    [Header("Pharmacological Details")]
    public RouteOfAdministration route;     

    [Tooltip("e.g., 'Check BP before and after', 'Monitor respiratory rate'")]
    [TextArea(2, 3)]
    public string safetyPrecautions;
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