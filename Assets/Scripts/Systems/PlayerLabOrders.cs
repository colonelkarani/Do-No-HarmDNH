using System.Collections.Generic;
using UnityEngine;

public class PlayerLabOrders : MonoBehaviour
{
    public static PlayerLabOrders Instance { get; private set; }

    private HashSet<(PatientController patient, LabPanelTemplate panel, int stageIndex)> orderedKeys = new();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public bool WasOrderedThisStage(PatientController patient, LabPanelTemplate panel, int stageIndex)
    {
        return orderedKeys.Contains((patient, panel, stageIndex));
    }

    public void MarkOrdered(PatientController patient, LabPanelTemplate panel, int stageIndex)
    {
        orderedKeys.Add((patient, panel, stageIndex));
    }

    public void ClearForPatient(PatientController patient)
    {
        orderedKeys.RemoveWhere(k => k.patient == patient);
    }
}