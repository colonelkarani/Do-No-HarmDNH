using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewLabPanel", menuName = "DoNoHarm/Database/LabPanelTemplate")]
public class LabPanelTemplate : ScriptableObject
{
    [Header("Panel Identity")]
    public string panelName; // e.g., "Complete Blood Count (CBC)", "Urinalysis"
    public LabDiscipline discipline;

[Header("Sample Requirements")]
[Tooltip("What kind of sample must be collected to run this panel")]
public SampleSourceType requiredSampleSource;
public SampleCollectionMethod collectionMethod;
    
    [Header("What's Inside This Panel?")]
    [Tooltip("Drag all the individual LabTestTemplates that this panel outputs (e.g., WBC, Hb, Plt)")]
    public List<LabTestTemplate> includedComponents = new List<LabTestTemplate>();

    [Header("Procedural Checklist")]
    [Tooltip("List EVERY item the doctor needs for this test. Set the rules for missing items.")]
    public List<KitRequirement> requiredKitItems = new List<KitRequirement>();
}