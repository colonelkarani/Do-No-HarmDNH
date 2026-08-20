using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewBedsideTest", menuName = "DoNoHarm/Database/Bedside Test")]
public class BedsideTestData : ScriptableObject
{
    [Header("Identity")]
    public string testName;
    public string units;

    [Header("Required Items")]
    public ItemData primaryItem;
    public List<KitRequirement> consumableKitRequirements;

    [Header("Machine Requirement (alternative to primaryItem)")]
    [Tooltip("If true, this test needs a docked machine at the patient's station instead of a pocket item.")]
    public bool requiresDockedMachine;
    public MachineType requiredMachineType;

    [Header("Normal Ranges (Default Fallback)")]
    public BedsideNormalRange defaultRange;
    
    [Header("Named Ranges (Optional)")]
    [Tooltip("Add named ranges like 'Fasting', 'PostPrandial', 'Male', 'Female', 'Child', 'Elderly'")]
    public List<BedsideNamedRange> namedRanges = new List<BedsideNamedRange>();

    [Header("Panel Components (optional)")]
[Tooltip("Leave empty for a single-value test. Populate for a multi-value point-of-care panel " +
         "(e.g. Total Cholesterol, LDL, HDL, Triglycerides read in one action).")]
public List<BedsideComponentTemplate> components = new List<BedsideComponentTemplate>();

public bool IsPanel => components != null && components.Count > 0;

    [Header("Consumption")]
    public bool destroysPrimaryItem;

    [Header("Visual Result (optional)")]
    [Tooltip("If true, this test always shows an image result (e.g. ECG trace) alongside or instead of a numeric value.")]
    public bool hasImageResult;
    [Tooltip("Fallback images used when a stage has no authored image for this test (e.g. generic normal ECG traces). One is picked at random.")]
    public List<Sprite> normalFallbackImages = new List<Sprite>();
    [TextArea(2, 4)]
    [Tooltip("Stock report text shown alongside a fallback image, e.g. 'Normal sinus rhythm, no acute ST changes.'")]
    public string normalFallbackReportText = "No abnormality identified.";

    public BedsideNormalRange GetRange(string rangeName)
    {
        if (string.IsNullOrEmpty(rangeName))
            return defaultRange;

        var match = namedRanges.Find(r => string.Equals(r.rangeName, rangeName, System.StringComparison.OrdinalIgnoreCase));
        if (match != null)
            return match.range;

        Debug.LogWarning($"[BedsideTest] No named range '{rangeName}' found for {testName}. Using default.");
        return defaultRange;
    }

    public BedsideNormalRange GetRange(BiologicalSex sex)
    {
        return GetRange(sex.ToString());
    }
}

[System.Serializable]
public struct BedsideNormalRange
{
    public float normalMin;
    public float normalMax;
    [TextArea(1, 2)] public string clinicalNote;
}

[System.Serializable]
public class BedsideNamedRange
{
    public string rangeName; // e.g., "Fasting", "PostPrandial", "Male"
    public BedsideNormalRange range;
}

[System.Serializable]
public class BedsideComponentDefinition
{
    public string componentName;   // e.g. "LDL Cholesterol"
    public string units;
    public BedsideNormalRange defaultRange;
    public List<BedsideNamedRange> namedRanges = new List<BedsideNamedRange>();

    public BedsideNormalRange GetRange(string rangeName)
    {
        if (string.IsNullOrEmpty(rangeName)) return defaultRange;
        var match = namedRanges.Find(r => string.Equals(r.rangeName, rangeName, System.StringComparison.OrdinalIgnoreCase));
        return match != null ? match.range : defaultRange;
    }
}