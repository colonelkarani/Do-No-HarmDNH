using UnityEngine;

[CreateAssetMenu(fileName = "NewLabTest", menuName = "DoNoHarm/Database/LabTestTemplate")]
public class LabTestTemplate : ScriptableObject
{
    [Header("Test Identity")]
    public string testComponentName; // e.g., "WBC", "Hemoglobin", "Troponin", "Sodium"
    public LabDiscipline discipline; // Groups it in UI
    
    [Header("Global Normal Reference Range")]
    public string globalReferenceRange; // e.g., "4.5 - 11.0"
    public string units;                // e.g., "x 10^9/L", "mg/dL"
    
    [Tooltip("Optional: The standard container or kit needed to run this test")]
    public string requiredKitName;     // e.g., "EDTA Tube", "Urinalysis Strip"
}