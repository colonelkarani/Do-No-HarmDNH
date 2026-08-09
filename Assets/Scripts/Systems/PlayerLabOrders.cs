using System.Collections.Generic;
using UnityEngine;

public class PlayerLabOrders : MonoBehaviour
{
    public static PlayerLabOrders Instance { get; private set; }

    private Dictionary<PatientController, HashSet<LabPanelTemplate>> orderedPanels 
        = new Dictionary<PatientController, HashSet<LabPanelTemplate>>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public bool WasOrdered(PatientController patient, LabPanelTemplate panel)
    {
        return orderedPanels.TryGetValue(patient, out var set) && set.Contains(panel);
    }

    public void MarkOrdered(PatientController patient, LabPanelTemplate panel)
    {
        if (!orderedPanels.TryGetValue(patient, out var set))
        {
            set = new HashSet<LabPanelTemplate>();
            orderedPanels[patient] = set;
        }
        set.Add(panel);
    }
}