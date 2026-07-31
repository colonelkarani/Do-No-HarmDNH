using UnityEngine;
using System.Collections.Generic;

[System.Serializable] 
public struct MinMaxRange
{
    public float Min;
    public float Max;
}

[CreateAssetMenu(fileName = "NewLabTest", menuName = "DoNoHarm/Database/LabTestTemplate")]
public class LabTestTemplate : ScriptableObject
{
    [Header("Test Identity")]
    public string testComponentName; // e.g., "WBC", "Hemoglobin", "Troponin", "Sodium"
    public LabDiscipline discipline; // Groups it in UI
    
    [Header("Global Normal Reference Range")]
    public MinMaxRange defaultRange; // e.g., "4.5 - 11.0"
    public string units;                // e.g., "x 10^9/L", "mg/dL"
 
    [Header("Specific Ranges (Optional)")]
    public List<NamedRange> specificRanges = new List<NamedRange>();

// Simple method to get a range by name
    public MinMaxRange GetRange(string name)
    {
        foreach (var range in specificRanges)
        {
            if (range.rangeName == name)
                return range.range;
        }
        return defaultRange; // Fallback to default
    }

      [Header("Procedural Checklist")]
    [Tooltip("List EVERY item the doctor needs for this test. Set the rules for missing items.")]
    public List<KitRequirement> requiredKitItems = new List<KitRequirement>();

}

[System.Serializable]
public class NamedRange
{
    public string rangeName; // e.g., "Male", "Female", "Pediatric"
    public MinMaxRange range;
}

// =========================================================================
// KIT REQUIREMENTS (For Procedural Checklists)
// =========================================================================

[System.Serializable]
public struct KitRequirement
{
    [Tooltip("The physical item the player must have (from your Day 1 ItemData)")]
    public ItemData item;

    [Tooltip("What happens if this item is missing when the test is performed?")]
    public KitRequirementType requirementType;
}