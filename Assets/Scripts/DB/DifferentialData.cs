using UnityEngine;

[CreateAssetMenu(fileName = "NewDifferential", menuName = "DoNoHarm/Database/Differential")]
public class DifferentialData : ScriptableObject
{
    public MedicalSystem system;
    public string diagnosisName = "e.g., Acute Myocardial Infarction";
    
    [TextArea(2, 4)]
    [Tooltip("Brief description or common synonyms for the UI")]
    public string shortDescription; 
}