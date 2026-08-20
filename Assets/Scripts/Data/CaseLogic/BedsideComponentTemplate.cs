using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewBedsideComponent", menuName = "DoNoHarm/Database/Bedside Component")]
public class BedsideComponentTemplate : ScriptableObject
{
    [Header("Identity")]
    public string componentName;   // e.g. "LDL Cholesterol"
    public string units;

    [Header("Normal Ranges")]
    public BedsideNormalRange defaultRange;
    public List<BedsideNamedRange> namedRanges = new List<BedsideNamedRange>();

    public BedsideNormalRange GetRange(string rangeName)
    {
        if (string.IsNullOrEmpty(rangeName)) return defaultRange;
        var match = namedRanges.Find(r => string.Equals(r.rangeName, rangeName, System.StringComparison.OrdinalIgnoreCase));
        return match != null ? match.range : defaultRange;
    }
}