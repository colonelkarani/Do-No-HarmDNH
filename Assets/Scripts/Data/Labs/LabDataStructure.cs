using UnityEngine;
using System.Collections.Generic;

// =========================================================================
// SINGLE LAB RESULTS (Points to Global Template)
// =========================================================================
[System.Serializable]
public class LabResult
{
    public LabDiscipline discipline; 

    [Tooltip("Drag the Lab Test from your Global Dictionary here (e.g., WBC, Troponin)")]
    public LabTestTemplate testTemplate; 
    
    [Header("This Patient's Specific Data")]
    public string patientValue; // e.g., "15.2"
    public bool isAbnormal = false;
    
    [TextArea(2, 3)]
    public string autoInterpretation; 

    [Header("Imaging & Visual Diagnostics")]
    public Sprite imagingResult;
    [TextArea(2, 3)] public string imageCaption;
}

// =========================================================================
// PANEL RESULTS (For CBC, U&A, etc.)
// =========================================================================
[System.Serializable]
public class LabPanelResult
{
    public LabPanelTemplate panelTemplate;
    public List<ComponentResult> componentResults = new List<ComponentResult>();

    public Sprite imagingResult;
    [TextArea(2, 3)] public string imageCaption;
}

[System.Serializable]
public class ComponentResult
{
    public LabTestTemplate componentTemplate; 

    [Header("This Patient's Data")]
    public string patientValue; 
    public bool isAbnormal = false;
    [TextArea(2, 3)] public string autoInterpretation; 
}