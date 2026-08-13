using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewBedsideTest", menuName = "DoNoHarm/Database/Bedside Test")]
public class BedsideTestData : ScriptableObject
{
    [Header("Identity")]
    public string testName;
    public string units;

    [Header("Required Items")]
    public ItemData primaryItem;
    public List<KitRequirement> consumableKitRequirements;

    [Header("Normal Ranges (Default Fallback)")]
    public BedsideNormalRange defaultRange;

    [Header("Named Ranges (Optional)")]
    [Tooltip("Add named ranges like 'Fasting', 'PostPrandial', 'Male', 'Female', 'Child', 'Elderly'")]
    public List<BedsideNamedRange> namedRanges = new List<BedsideNamedRange>();

    [Header("Consumption")]
    public bool destroysPrimaryItem;

    // ---- Public API (exactly like LabTestTemplate) ----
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

    // Convenience overload for sex (since we already have the enum)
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