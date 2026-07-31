using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewLabPanel", menuName = "DoNoHarm/Database/LabPanelTemplate")]
public class LabPanelTemplate : ScriptableObject
{
    [Header("Panel Identity")]
    public string panelName; // e.g., "Complete Blood Count (CBC)", "Urinalysis"
    public LabDiscipline discipline;
    
    [Header("What's Inside This Panel?")]
    [Tooltip("Drag all the individual LabTestTemplates that this panel outputs (e.g., WBC, Hb, Plt)")]
    public List<LabTestTemplate> includedComponents = new List<LabTestTemplate>();

    [Header("Logistics")]
    [Tooltip("What physical item must the doctor be holding to run this test? Links to your ItemData inventory.")]
    public ItemData requiredKitItem; 
}