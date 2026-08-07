using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalLabPanelDB", menuName = "DoNoHarm/Database/LabPanelDatabase")]
public class LabPanelDatabase : ScriptableObject
{
    [Tooltip("Add every lab panel your game supports here (e.g., CBC, Urinalysis, LFTs)")]
    public List<LabPanelTemplate> allLabPanels = new List<LabPanelTemplate>();
} 