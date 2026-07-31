using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewDifferential", menuName = "DoNoHarm/Database/Differential")]
public class DifferentialData : ScriptableObject
{
    [Header("Identity")]
    public MedicalSystem system;
    public string diagnosisName = "e.g., Acute Myocardial Infarction";
    
    [TextArea(2, 4)]
    public string shortDescription; 

    [Header("Clinical Profile (For Doctor's Reference)")]
    [Tooltip("What does this disease typically look like? (e.g., 'Crushing chest pain radiating to jaw')")]
    [TextArea(2, 4)]
    public string classicPresentation;

    [Tooltip("Symptoms or findings that RULE OUT this diagnosis (e.g., 'Absence of fever makes infection unlikely')")]
    public List<string> redFlagsThatRuleOut = new List<string>();

    [Tooltip("Symptoms or findings that STRONGLY CONFIRM this diagnosis (Pathognomonic signs)")]
    public List<string> pathognomonicSigns = new List<string>();

    [Header("Standard Workup")]
    [Tooltip("What labs/imaging do you normally order to prove or disprove this? (Drag from Global Lab DB)")]
    public List<LabTestTemplate> standardInvestigations = new List<LabTestTemplate>();
}